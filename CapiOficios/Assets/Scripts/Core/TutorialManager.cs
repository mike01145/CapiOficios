using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public enum StepCompletion { Button, GameStep, Feedback }

[Serializable]
public class TutorialStep
{
    [TextArea(2, 4)] public string text;
    [Tooltip("Texto del capibara. Vacío = usa 'text'.")]
    [TextArea(1, 3)] public string helpText;
    [Tooltip("Si está tildado, este paso se saltea en modo Assisted.")]
    public bool onlyGuided;
    [Tooltip("Texto en la lista desplegable. Vacío = este paso no aparece en la lista.")]
    public string listLabel;
    public StepCompletion completion;
    public GameStep gameStep;          // si completion = GameStep
    public Feedback feedback;          // si completion = Feedback (ej. Pickup, Place)
    [Tooltip("Opcional: el Feedback solo cuenta si viene de este objeto (o un hijo).")]
    public Transform feedbackSource;

    [Tooltip("Se activan al empezar este paso.")]
    public GameObject[] reveal;
    [Tooltip("Se resaltan y se pueden clickear.")]
    public Highlightable[] targets;
    [Tooltip("Se pueden clickear pero no se resaltan.")]
    public Highlightable[] alsoAllowed;
    [Tooltip("Elemento de UI al que apunta la flecha (ej. el panel de receta).")]
    public RectTransform uiTarget;
    [Tooltip("Paso de espera: bloquea todos los clicks hasta que termine.")]
    public bool lockClicks;
}

[Serializable]
public class TutorialSequence
{
    public string name;
    public Drink drink;
    [TextArea(2, 5)] public string recipe;

    [Header("Reutilizar pasos de otra secuencia")]
    public int baseSequence = -1;       // -1 = no reutiliza
    public int baseFrom = 1;            // primer paso a copiar (salteando la bienvenida)
    public int baseTo = 13;             // hasta acá, sin incluir (hasta Extract)
    public TutorialStep[] introSteps;
    public TutorialStep[] steps;
    [NonSerialized] public TutorialStep[] built;
    public TutorialStep[] Final => built ?? steps;
}

public class TutorialManager : MonoBehaviour
{
    public enum Mode { Guided, Assisted }
    [Header("Configuración")]
    [SerializeField] private Mode _mode = Mode.Guided;
    [SerializeField] private TutorialSequence[] _sequences;
    [Tooltip("Solo Assisted: qué secuencia usar. -1 = al azar.")]
    [SerializeField] private int _assistedSequence = -1;
    [SerializeField] private ServePoint _servePoint;
    [SerializeField] private StepTracker _tracker;                 // opcional
    [Header("Pedidos (solo Assisted)")]
    [SerializeField] private OrderPopup _orderPopup;
    [SerializeField] private int _ordersToServe = 3;
    [SerializeField] private float _nextOrderDelay = 2.8f;       // lo que dura el cartel de "Bebida lista"
    [Tooltip("Slots a liberar al empezar cada pedido (cabezal, molinillo, slot de la taza, varilla).")]
    [SerializeField] private ItemSlot[] _slotsToClear;
    [Tooltip("Objetos que vuelven limpios a su lugar en cada pedido (portafiltro, taza, jarra).")]
    [SerializeField] private Carryable[] _itemsToReset;
    [Tooltip("Siempre clickeables en modo Guided (ej. el tacho).")]
    [SerializeField] private Highlightable[] _alwaysAllowed;
    [SerializeField] private GameObject _servePointObject;
    [Header("UI")]
    [SerializeField] private GameObject _panel;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Button _nextButton;
    [SerializeField] private TextMeshProUGUI _recipeText;
    [SerializeField] private RectTransform _uiArrow;
    [SerializeField] private Vector2 _arrowOffset = new(0f, -70f);
    [Header("Ayuda automática")]
    [SerializeField] private int _mistakesForHelp = 3;
    [Header("Capibara")]
    [SerializeField] private GameObject _helpBubble;
    [SerializeField] private Button _helpButton;
    [SerializeField] private DialogBubble _helpText;
    [SerializeField] private float _helpSeconds = 4f;
    [Header("Sonidos")]
    [SerializeField] private AudioClip _stepDoneSound;      // al completar un paso
    [SerializeField] private AudioClip _stepDoneCoffeSound;      // al completar un paso
    [SerializeField, Range(0f, 1f)] private float _stepSoundVolume = 0.8f;
    [Header("Eventos")]
    [SerializeField] private UnityEvent _onFinished;
    public TutorialSequence GetCurrentSequence => _running ? _sequences[_seqIndex] : null;
    public int GetCurrentStepIndex => _stepIndex;
    public bool GetIsAssisted => _mode == Mode.Assisted;
    public bool GetIsLastSequence => _mode == Mode.Assisted
    ? _served + 1 >= _ordersToServe
    : _seqIndex + 1 >= _sequences.Length;

    public event EventHandler<SequenceStartedArgs> OnSequenceStarted;
    public event EventHandler<SequenceStartedArgs> OnStepChanged;
    public class SequenceStartedArgs : EventArgs
    {
        public TutorialSequence sequence;
        public int stepIndex;
    }
    private int _seqIndex;
    private int _stepIndex = -1;
    private int _mistakes;
    private bool _running;
    private int _served;
    private int _lastPick = -1;
    private int _pendingSeq;
    private Highlightable[] _guided = new Highlightable[0];
    private Highlightable[] _helped = new Highlightable[0];
    private Coroutine _helpRoutine;
    private Vector3 _arrowBase;

    private TutorialStep Current =>
        _running ? _sequences[_seqIndex].Final[_stepIndex] : null;
    private void OnEnable()
    {
        GameEvents.OnStepCompleted += TutorialManager_OnStepCompleted;
        GameEvents.OnFeedbackRaised += TutorialManager_OnFeedback;
    }

    private void OnDisable()
    {
        GameEvents.OnStepCompleted -= TutorialManager_OnStepCompleted;
        GameEvents.OnFeedbackRaised -= TutorialManager_OnFeedback;
    }
    private void Awake()
    {
        if (_sequences == null) return;

        for (int i = 0; i < _sequences.Length; i++)
        {
            var s = _sequences[i];
            if (s.baseSequence < 0 || s.baseSequence >= i) { s.built = s.steps; continue; }

            var b = _sequences[s.baseSequence].Final;
            var list = new System.Collections.Generic.List<TutorialStep>(s.introSteps);
            for (int k = s.baseFrom; k < Mathf.Min(s.baseTo, b.Length); k++) list.Add(b[k]);
            list.AddRange(s.steps);
            s.built = list.ToArray();
        }
    }
    private void Start()
    {
        if (_sequences == null || _sequences.Length == 0) return;

        Highlightable.ClickFilter = IsClickAllowed;
        if (_nextButton != null) _nextButton.onClick.AddListener(OnNextClicked);
        if (_helpBubble != null) _helpBubble.SetActive(false);
        if (_uiArrow != null) _uiArrow.gameObject.SetActive(false);
        if (_panel != null) _panel.SetActive(_mode == Mode.Guided);
        if (_helpButton != null) _helpButton.onClick.AddListener(ShowHelp);

        if (_mode == Mode.Guided)
        {
            // todo lo que se "revela" arranca oculto
            foreach (var seq in _sequences)
                foreach (var st in seq.Final)
                    foreach (var go in st.reveal) if (go != null) go.SetActive(false);
            BeginSequence(0);
        }
        else
        {
            NextOrder();
        }
    }

    private void OnDestroy()
    {
        if (Highlightable.ClickFilter == IsClickAllowed) Highlightable.ClickFilter = null;
    }

    private void Update()
    {
        if (_uiArrow != null && _uiArrow.gameObject.activeSelf)
            _uiArrow.position = _arrowBase + Vector3.up * (Mathf.Sin(Time.unscaledTime * 6f) * 10f);
    }

    private void TutorialManager_OnStepCompleted(object sender, GameEvents.StepCompletedEventArgs e)
    {
        var s = Current;
        if (s == null) return;

        if (s.completion == StepCompletion.GameStep && s.gameStep == e.Step) { Advance(); return; }

        if (_mode == Mode.Assisted)
        {
            var steps = _sequences[_seqIndex].Final;
            for (int i = _stepIndex + 1; i < steps.Length; i++)
                if (steps[i].completion == StepCompletion.GameStep && steps[i].gameStep == e.Step)
                {
                    GoToStep(i + 1);
                    AudioManager.PlaySfx(_stepDoneCoffeSound, _stepSoundVolume);
                    return;
                }
        }
    }

    private void TutorialManager_OnFeedback(object sender, GameEvents.FeedbackEventArgs e)
    {
        if (_running && (e.Feedback == Feedback.Refused ||
                     e.Feedback == Feedback.WrongDrink))
            RegisterMistake();

        var s = Current;

        if (s == null ||
            s.completion != StepCompletion.Feedback ||
            s.feedback != e.Feedback)
            return;

        if (s.feedbackSource != null &&
            (e.Source == null ||
             !(e.Source == s.feedbackSource ||
               e.Source.IsChildOf(s.feedbackSource))))
            return;

        Advance();
    }
    // ---------- Flujo ----------
    private void BeginSequence(int index)
    {
        _seqIndex = index;
        _running = true;
        var seq = _sequences[index];


        if (_recipeText != null) _recipeText.text = seq.recipe;
        if (_servePoint != null) _servePoint.SetOrder((int)seq.drink);
        if (_tracker != null) _tracker.ResetAll();

        if (_mode == Mode.Guided && _servePointObject != null)
            _servePointObject.SetActive(false);

        if (_mode == Mode.Assisted)
            foreach (var st in seq.Final)
                foreach (var go in st.reveal) if (go != null) go.SetActive(true);

        OnSequenceStarted?.Invoke(this, new SequenceStartedArgs { sequence = _sequences[index], stepIndex = 0 });
        GoToStep(0);
    }

    private void GoToStep(int index)
    {
        ClearGuides();
        ClearHelp();
        HideHelpBubble();
        _mistakes = 0;

        var steps = _sequences[_seqIndex].Final;

        // En Assisted los pasos de "Siguiente" (introducción) no existen
        if (_mode == Mode.Assisted)
            while (index < steps.Length && (steps[index].completion == StepCompletion.Button || steps[index].onlyGuided)) index++;

        if (index >= steps.Length) { EndSequence(); return; }

        _stepIndex = index;
        OnStepChanged?.Invoke(this, new SequenceStartedArgs { sequence = _sequences[_seqIndex], stepIndex = index });
        if (_mode != Mode.Guided) return;

        var s = steps[index];
        foreach (var go in s.reveal) if (go != null) go.SetActive(true);
        SetGuides(s.targets);

        _panel.SetActive(true);
        _text.text = s.text;
        if (_nextButton != null) _nextButton.gameObject.SetActive(s.completion == StepCompletion.Button);

        if (_uiArrow != null)
        {
            bool hasArrow = s.uiTarget != null;
            _uiArrow.gameObject.SetActive(hasArrow);
            if (hasArrow) _arrowBase = s.uiTarget.position + (Vector3)_arrowOffset;
        }
    }

    private void EndSequence()
    {
        if (_mode == Mode.Guided && _seqIndex + 1 < _sequences.Length)
        {
            BeginSequence(_seqIndex + 1);
            return;
        }

        if (_mode == Mode.Assisted && _served + 1 < _ordersToServe)
        {
            _served++;
            _running = false;
            ClearGuides();
            ClearHelp();
            StartCoroutine(NextOrderAfterDelay());
            return;
        }

        _running = false;
        ClearGuides();
        ClearHelp();

        if (_panel != null) _panel.SetActive(false);
        if (_uiArrow != null) _uiArrow.gameObject.SetActive(false);
        if (_servePointObject != null) _servePointObject.SetActive(true);
        _onFinished?.Invoke();
    }

    private void Advance()
    {
        AudioManager.PlaySfx(_stepDoneSound, _stepSoundVolume);
        GoToStep(_stepIndex + 1);
    }

    private void OnNextClicked()
    {
        if (Current != null && Current.completion == StepCompletion.Button) Advance();
    }
    private void RegisterMistake()
    {
        var s = Current;
        if (s == null || s.lockClicks || s.completion == StepCompletion.Button) return;

        _mistakes++;
        if (_mistakes >= _mistakesForHelp)
        {
            _mistakes = 0;
            ShowHelp();   // el capibara habla y resalta lo que hay que hacer
        }
    }
    private IEnumerator NextOrderAfterDelay()
    {
        yield return new WaitForSecondsRealtime(_nextOrderDelay);
        NextOrder();
    }

    private void NextOrder()
    {
        ResetStations();

        int n = _sequences.Length;
        int pick;
        do { pick = UnityEngine.Random.Range(0, n); } while (n > 1 && pick == _lastPick);   // no repite la anterior
        _lastPick = pick;
        _pendingSeq = pick;

        if (_orderPopup != null) _orderPopup.Show(_sequences[pick].drink, StartPendingOrder);
        else StartPendingOrder();
    }

    private void StartPendingOrder() => BeginSequence(_pendingSeq);

    private void ResetStations()
    {
        var hand = PlayerHand.Instance;
        if (hand != null && hand.GetHeld != null)
        {
            hand.GetHeld.ResetState();
            hand.ReturnHeldHome();
        }

        if (_slotsToClear != null)
        {
            foreach (var s in _slotsToClear)
            {
                if (s == null) continue;
                s.ClearPlaced();
                if (s is Grinder g) g.ResetGrinder();
            }
        }

        if (_itemsToReset != null)
            foreach (var c in _itemsToReset)
            {
                if (c == null) continue;
                c.GetBusy = false;
                c.ResetState();
                c.ReturnHome();
            }
    }
    // ---------- Bloqueo de clicks (solo Guided) ----------
    private bool IsClickAllowed(Highlightable h)
    {
        if (_mode != Mode.Guided || !_running) return true;
        if (Current != null && Current.lockClicks)
        {
            GameEvents.ShowMessage("Esperá a que termine.");
            return false;
        }
        if (Contains(_alwaysAllowed, h)) return true;

        if (Current != null && !Contains(Current.targets, h) && !Contains(Current.alsoAllowed, h))
            RegisterMistake();
        // lo de los pasos actuales y anteriores sigue permitido (para poder re-agarrarlo)
        for (int q = 0; q <= _seqIndex; q++)
        {
            var steps = _sequences[q].Final;
            int last = (q == _seqIndex) ? _stepIndex : steps.Length - 1;
            for (int i = 0; i <= last; i++)
                if (Contains(steps[i].targets, h) || Contains(steps[i].alsoAllowed, h)) return true;
        }

        GameEvents.ShowMessage("Seguí el paso de la guía.");
        return false;
    }

    private static bool Contains(Highlightable[] list, Highlightable h)
    {
        if (list == null) return false;
        foreach (var x in list) if (x == h) return true;
        return false;
    }

    // ---------- Resaltado ----------
    private void SetHelp(Highlightable[] list)
    {
        _helped = list ?? new Highlightable[0];
        foreach (var h in _helped) if (h != null) h.SetHelp(true);
    }
    private void ClearHelp()
    {
        foreach (var h in _helped) if (h != null) h.SetHelp(false);
        _helped = new Highlightable[0];
    }
    private void SetGuides(Highlightable[] list)
    {
        _guided = list ?? new Highlightable[0];
        foreach (var h in _guided) if (h != null) h.SetGuide(true);
    }

    private void ClearGuides()
    {
        foreach (var h in _guided) if (h != null) h.SetGuide(false);
        _guided = new Highlightable[0];
    }

    // ---------- Capibara: conectalo al OnClick del botón del capibara ----------
    private void ShowHelp()
    {
        if (!_running) return;
        if (_helpBubble == null || _helpText == null) return;

        var s = Current;
        _helpBubble.SetActive(true);

        if (s == null)
        {
            _helpText.SetText("¡Ya terminaste todo!");
        }
        else
        {
            ClearHelp();
            _helpText.SetText(string.IsNullOrEmpty(s.helpText) ? s.text : s.helpText);
            SetHelp(s.targets);
        }

        if (_helpRoutine != null) StopCoroutine(_helpRoutine);
        _helpRoutine = StartCoroutine(HelpTimer());
    }

    private IEnumerator HelpTimer()
    {
        yield return new WaitForSecondsRealtime(_helpSeconds);
        _helpRoutine = null;
        _helpBubble.SetActive(false);
        ClearHelp();
    }

    private void HideHelpBubble()
    {
        if (_helpRoutine != null)
        {
            StopCoroutine(_helpRoutine);
            _helpRoutine = null;
        }
        if (_helpBubble != null) _helpBubble.SetActive(false);
    }
}