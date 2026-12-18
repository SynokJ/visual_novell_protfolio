using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class NovelController : MonoBehaviour
{
    public event Action<AbstractNovelGraphNodeModel> OnModelActivated = delegate { };
    public event Action<NovelChapterTransitionModel> OnTransitionActivated = delegate { };
    public event Action<int> OnInterestChanged = delegate { };

    // Timur's interest in Aika, accumulated from choices; lives per controller so every playthrough starts at 0.
    public int Interest { get; private set; }

    [SerializeField] protected NovelModel model = default;
    [SerializeField] protected NovelChapterTransitionModel startTransition = default;

    [SerializeField] protected Button nextButton = default;

    [Space, Header("Choice Buttons:")]
    [SerializeField] protected Button firstChoiceButton = default;
    [SerializeField] protected Button secondChoiceButton = default;
    [SerializeField] protected Button thirdChoiceButton = default;

    protected AbstractNovelGraphNodeModel nextSpeachModel = default;
    protected NovelItemChoiceableModel currentSpeachChoiceableModel = default;

    private NovelChapterTransitionModel currentTransition = default;
    private bool isShowingTransition;

    protected virtual void Awake()
    {
        model.Init();
    }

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
        if (startTransition != null)
        {
            ActivateTransition(startTransition);
        }
        else
        {
            nextSpeachModel = model.NovelItemsModel.FirstOrDefault();
            StepNovelProgression();
        }
    }

    public virtual void StepNovelProgression()
    {
        if (isShowingTransition)
        {
            FinishTransition();
            return;
        }

        while (nextSpeachModel is NovelInterestBranchModel branchModel)
        {
            nextSpeachModel = branchModel.Resolve(Interest);
        }

        if (nextSpeachModel is NovelChapterTransitionModel transitionModel)
        {
            ActivateTransition(transitionModel);
            return;
        }

        foreach (AbstractNovelItemModel tempItemModel in model.NovelItemsModel)
        {
            if (tempItemModel.Equals(nextSpeachModel))
            {
                OnModelActivated(tempItemModel);

                if (tempItemModel is NovelItemChoiceableModel choiceableModel)
                {
                    currentSpeachChoiceableModel = choiceableModel;
                    nextButton.gameObject.SetActive(false);
                }
                else
                {
                    currentSpeachChoiceableModel = null;
                    nextButton.gameObject.SetActive(true);
                    Switch(tempItemModel);
                }

                break;
            }
        }
    }

    protected virtual void ActivateTransition(NovelChapterTransitionModel transitionModel)
    {
        currentTransition = transitionModel;
        isShowingTransition = true;

        nextButton.gameObject.SetActive(true);
        currentSpeachChoiceableModel = null;

        OnTransitionActivated(transitionModel);
    }

    protected virtual void FinishTransition()
    {
        if (currentTransition == null)
        {
            isShowingTransition = false;
            nextSpeachModel = model.NovelItemsModel.FirstOrDefault();
            StepNovelProgression();
            return;
        }

        nextSpeachModel = currentTransition.StartNovelModel;

        currentTransition = null;
        isShowingTransition = false;

        StepNovelProgression();
    }

    private void OnFirstChoiceClicked()
    {
        if (currentSpeachChoiceableModel == null) return;

        currentSpeachChoiceableModel.FirstChoiceSelect();
        UpdateByChoice();
    }

    private void OnSecondChoiceClicked()
    {
        if (currentSpeachChoiceableModel == null) return;

        currentSpeachChoiceableModel.SecondChoiceSelect();
        UpdateByChoice();
    }

    private void OnThirdChoiceClicked()
    {
        if (currentSpeachChoiceableModel == null) return;

        currentSpeachChoiceableModel.ThirdChoiceSelect();
        UpdateByChoice();
    }

    protected virtual void UpdateByChoice()
    {
        AbstractNovelGraphNodeModel chosenModel = currentSpeachChoiceableModel.TryGetProgressModel(default);
        ChangeInterest(currentSpeachChoiceableModel.SelectedInterestChange);
        currentSpeachChoiceableModel.ResetSelection();

        if (chosenModel == null)
        {
            Debug.LogError($"Choice on '{currentSpeachChoiceableModel.name}' has no target model assigned.");
            return;
        }

        // Route through the normal flow so a choice leading to another choice,
        // a chapter transition or the end of a branch is handled like any other node.
        nextSpeachModel = chosenModel;
        StepNovelProgression();
    }

    protected virtual void ChangeInterest(int delta)
    {
        if (delta == 0) return;

        Interest += delta;
        OnInterestChanged(Interest);
    }

    protected virtual void Switch(AbstractNovelGraphNodeModel tempItemModel)
    {
        if (tempItemModel is AbstractNovelItemModel novelItemModel &&
            novelItemModel.ChapterTransitionModel != null)
        {
            nextSpeachModel = novelItemModel.ChapterTransitionModel;
            return;
        }

        nextSpeachModel = tempItemModel.TryGetProgressModel(tempItemModel);
    }
}