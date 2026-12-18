using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class NovelController : MonoBehaviour, INovelFlow
{
    // Guards against branches that point back at each other.
    private const int MAX_REDIRECTS = 100;

    // Texts are passed already formatted, so views never deal with tokens.
    public event Action<AbstractNovelItemModel, string, string> OnModelActivated = delegate { };
    public event Action<IReadOnlyList<string>> OnChoicesActivated = delegate { };
    public event Action<string> OnTransitionActivated = delegate { };

    public IReadOnlyGameState State => state;

    [Tooltip("Where a new game begins: a line, a chapter title or a branch.")]
    [SerializeField, FormerlySerializedAs("startTransition")] protected AbstractNovelGraphNodeModel startNode = default;

    [SerializeField] protected Button nextButton = default;

    [Space, Header("Choice Buttons:")]
    [SerializeField] protected Button firstChoiceButton = default;
    [SerializeField] protected Button secondChoiceButton = default;
    [SerializeField] protected Button thirdChoiceButton = default;

    [Space, Header("Start Screen Choices:")]
    [SerializeField] protected VariableModel facultyVariable = default;
    [SerializeField] protected VariableModel outfitVariable = default;
    [SerializeField] protected OutfitCatalogModel outfitCatalog = default;
    [SerializeField] protected CustomizationManager customization = default;

    // New every time the Game scene loads; replaced when a save is continued.
    private GameState state = new GameState();
    private readonly IGameSaveStorage storage = new PlayerPrefsGameSaveStorage();

    // The state as it was before the node on screen was entered, so loading applies its effects only once.
    private GameState checkpoint;

    private AbstractNovelGraphNodeModel nextModel;
    private AbstractNovelGraphNodeModel redirect;
    private IReadOnlyList<NovelChoice> currentChoices;

    protected virtual void OnEnable()
    {
        firstChoiceButton.onClick.AddListener(OnFirstChoiceClicked);
        secondChoiceButton.onClick.AddListener(OnSecondChoiceClicked);
        thirdChoiceButton.onClick.AddListener(OnThirdChoiceClicked);
    }

    // Remove only our own listeners: other components (click sounds) share these buttons.
    protected virtual void OnDisable()
    {
        firstChoiceButton.onClick.RemoveListener(OnFirstChoiceClicked);
        secondChoiceButton.onClick.RemoveListener(OnSecondChoiceClicked);
        thirdChoiceButton.onClick.RemoveListener(OnThirdChoiceClicked);
    }

    protected virtual void Start()
    {
        if (startNode == null)
        {
            Debug.LogError("NovelController has no start node assigned.", this);
            return;
        }

        if (LaunchRequest.ConsumeContinue() && TryContinue()) return;

        NewGameSettings settings = LaunchRequest.ConsumeNewGame();

        if (settings != null)
            Begin(settings);

        GoTo(startNode);
    }

    private void Begin(NewGameSettings settings)
    {
        state.SetPlayerName(settings.PlayerName);
        state.Set(facultyVariable, settings.Faculty);
        state.Set(outfitVariable, settings.Outfit);
        WearStartingOutfit();
    }

    private void WearStartingOutfit()
    {
        int outfit = state.Get(outfitVariable);

        if (outfit < 0 || outfit >= outfitCatalog.Outfits.Count)
        {
            Debug.LogError($"Outfit {outfit} is not in the catalog.", this);
            return;
        }

        customization.WearBody(outfitCatalog.Outfits[outfit].BodyAttachment);
    }

    public bool SaveGame()
    {
        if (checkpoint == null)
        {
            Debug.LogError("There is nothing to save yet.", this);
            return false;
        }

        storage.Save(checkpoint);
        return true;
    }

    private bool TryContinue()
    {
        if (!storage.TryLoad(out GameState saved)) return false;

        AbstractNovelGraphNodeModel node = NovelNodeLibrary.Find(saved.CurrentNodeId);

        if (node == null)
        {
            Debug.LogError($"Saved story node '{saved.CurrentNodeId}' no longer exists, starting over.", this);
            return false;
        }

        state = saved;
        GoTo(node);
        return true;
    }

    public virtual void StepNovelProgression()
    {
        // Nothing to go to means the story has ended, or a choice is still pending.
        if (nextModel != null)
            GoTo(nextModel);
    }

    private void GoTo(AbstractNovelGraphNodeModel node)
    {
        for (int i = 0; i < MAX_REDIRECTS && node != null; i++)
        {
            redirect = null;
            state.SetCurrentNodeId(node.Id);
            checkpoint = state.Clone();
            node.Enter(this);
            node = redirect;
        }

        if (node != null)
            Debug.LogError($"Story keeps redirecting, stopped at '{node.name}'.", node);
    }

    void INovelFlow.Apply(IReadOnlyList<Effect> effects)
    {
        foreach (Effect effect in effects)
            effect.Apply(state);
    }

    void INovelFlow.Redirect(AbstractNovelGraphNodeModel next)
    {
        if (next == null)
            Debug.LogError("A story branch has no target assigned.");

        redirect = next;
    }

    void INovelFlow.ShowLine(AbstractNovelItemModel line, AbstractNovelGraphNodeModel next)
    {
        currentChoices = null;
        nextModel = next;
        nextButton.gameObject.SetActive(true);

        ActivateLine(line);
    }

    void INovelFlow.ShowChoices(AbstractNovelItemModel line, IReadOnlyList<NovelChoice> choices)
    {
        if (choices.Count == 0)
            Debug.LogError($"No choice is available on '{line.name}'.", line);

        currentChoices = choices;
        nextModel = null;
        nextButton.gameObject.SetActive(false);

        string[] texts = new string[choices.Count];

        for (int i = 0; i < choices.Count; i++)
            texts[i] = Format(choices[i].Text);

        ActivateLine(line);
        OnChoicesActivated(texts);
    }

    void INovelFlow.ShowChapter(NovelChapterTransitionModel chapter)
    {
        currentChoices = null;
        nextModel = chapter.StartNovelModel;
        nextButton.gameObject.SetActive(true);

        if (nextModel == null)
            Debug.LogError($"Chapter '{chapter.name}' has no start model assigned.", chapter);

        OnTransitionActivated(Format(chapter.ChapterTitle));
    }

    private void ActivateLine(AbstractNovelItemModel line)
        => OnModelActivated(line, Format(line.NameText), Format(line.SpeachText));

    private string Format(string text)
        => StoryText.Format(text, state);

    private void OnFirstChoiceClicked() => Choose(0);

    private void OnSecondChoiceClicked() => Choose(1);

    private void OnThirdChoiceClicked() => Choose(2);

    private void Choose(int index)
    {
        if (currentChoices == null || index >= currentChoices.Count) return;

        NovelChoice choice = currentChoices[index];

        if (choice.Target == null)
        {
            Debug.LogError($"Choice '{choice.Text}' has no target model assigned.");
            return;
        }

        currentChoices = null;
        ((INovelFlow)this).Apply(choice.Effects);
        GoTo(choice.Target);
    }
}
