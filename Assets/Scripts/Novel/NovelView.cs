using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(NovelController))]
public class NovelView : MonoBehaviour
{
    [Header("Text Components:")]
    [SerializeField] protected Text nameText = default;
    [SerializeField] protected Text speachText = default;
    [SerializeField] protected Text firstChoiceText = default;
    [SerializeField] protected Text secondChoiceText = default;
    [SerializeField] protected Text thirdChoiceText = default;

    [Space, Header("Image Components:")]
    [SerializeField] protected Image characterImage = default;
    [SerializeField] protected Image backgroundImage = default;
    [SerializeField] protected Image firstChoiceImage = default;
    [SerializeField] protected Image secondChoiceImage = default;
    [SerializeField] protected Image thirdChoiceImage = default;

    [Space, Header("Choice Buttons:")]
    [SerializeField] protected Button firstChoiceButton = default;
    [SerializeField] protected Button secondChoiceButton = default;
    [SerializeField] protected Button thirdChoiceButton = default;

    [Space, Header("Transition Components:")]
    [SerializeField] protected Image transitionBackground = default;
    [SerializeField] protected Text transitionText = default;

    [Space, Header("Customization Components:")]
    [SerializeField] protected RawImage customableCharactreImage = default;

    protected NovelController controller = default;
    protected Coroutine nameCoroutine = default;
    protected Coroutine speachCoroutine = default;
    protected bool isTransitioning = false;

    private Coroutine transitionFadeCoroutine;
    private Coroutine transitionTextCoroutine;

    protected virtual void OnEnable()
    {
        controller.OnModelActivated += OnModelActivate;
        controller.OnChoicesActivated += ShowChoices;
        controller.OnTransitionActivated += OnTransitionActivated;
    }

    protected virtual void OnDisable()
    {
        controller.OnModelActivated -= OnModelActivate;
        controller.OnChoicesActivated -= ShowChoices;
        controller.OnTransitionActivated -= OnTransitionActivated;
    }

    protected virtual void Awake()
        => controller = GetComponent<NovelController>();

    private void OnTransitionActivated(NovelChapterTransitionModel model)
    {
        if (transitionFadeCoroutine != null)
        {
            StopCoroutine(transitionFadeCoroutine);
            transitionFadeCoroutine = null;
        }

        if (transitionTextCoroutine != null)
        {
            StopCoroutine(transitionTextCoroutine);
            transitionTextCoroutine = null;
        }

        transitionBackground.gameObject.SetActive(true);
        transitionBackground.enabled = true;

        transitionText.gameObject.SetActive(true);
        transitionText.enabled = true;

        SetTransitionAlpha(1f);

        transitionText.text = "";
        transitionTextCoroutine = StartCoroutine(SetTextWithDelay(transitionText, model.ChapterTitle));

        firstChoiceImage.raycastTarget = false;
        secondChoiceImage.raycastTarget = false;
        thirdChoiceImage.raycastTarget = false;

        isTransitioning = true;
    }

    private void OnModelActivate(AbstractNovelItemModel model)
    {
        if (!isTransitioning)
        {
            transitionBackground.enabled = false;
            transitionText.enabled = false;
        }
        else
        {
            if (transitionFadeCoroutine != null)
                StopCoroutine(transitionFadeCoroutine);

            transitionFadeCoroutine = StartCoroutine(SetVisibilityStatusWithDelay());
            isTransitioning = false;
        }

        if (!nameCoroutine.IsUnityNull())
            StopCoroutine(nameCoroutine);
        nameCoroutine = StartCoroutine(SetTextWithDelay(nameText, model.NameText));

        if (!speachCoroutine.IsUnityNull())
            StopCoroutine(speachCoroutine);
        speachCoroutine = StartCoroutine(SetTextWithDelay(speachText, model.SpeachText));

        HideChoices();

        if (model.CharacterSprite != null && !model.CharacterSprite.name.ToLower().Trim().Equals("Aika".ToLower().Trim()))
        {
            characterImage.enabled = !model.CharacterSprite.IsUnityNull();
            characterImage.sprite = model.CharacterSprite;
            characterImage.preserveAspect = true;
            customableCharactreImage.enabled = false;
        }
        else
        {
            characterImage.enabled = false;

            customableCharactreImage.enabled = true;
            customableCharactreImage.gameObject.SetActive(!model.CharacterSprite.IsUnityNull());
        }

        if (characterImage.TryGetComponent(out Animator animator))
            animator.SetTrigger(model?.CharacterAnimTrigger);

        firstChoiceImage.raycastTarget = true;
        secondChoiceImage.raycastTarget = true;
        thirdChoiceImage.raycastTarget = true;

        backgroundImage.sprite = model.BackgroundSprite;
        backgroundImage.preserveAspect = true;
    }

    protected IEnumerator SetTextWithDelay(Text currentText, string textData)
    {
        string targetText = textData;
        string tempText = default;

        for (int i = 0; i < targetText.Length; i++)
        {
            tempText += targetText[i];
            yield return new WaitForEndOfFrame();
            currentText.text = tempText;
        }
    }

    protected IEnumerator SetVisibilityStatusWithDelay(bool status = false)
    {
        SetTransitionAlpha(1f);

        float duration = 0.6f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            SetTransitionAlpha(alpha);
            yield return null;
        }

        SetTransitionAlpha(0f);

        transitionBackground.enabled = status;
        transitionText.enabled = status;

        transitionFadeCoroutine = null;
    }

    private void SetTransitionAlpha(float alpha)
    {
        Color bgColor = transitionBackground.color;
        bgColor.a = alpha;
        transitionBackground.color = bgColor;

        Color textColor = transitionText.color;
        textColor.a = alpha;
        transitionText.color = textColor;
    }

    private void ShowChoices(IReadOnlyList<NovelChoice> choices)
    {
        if (choices.Count > 3)
            Debug.LogError($"Only 3 choice buttons exist, {choices.Count - 3} choices are hidden.", this);

        ShowChoice(firstChoiceButton, firstChoiceText, choices, 0);
        ShowChoice(secondChoiceButton, secondChoiceText, choices, 1);
        ShowChoice(thirdChoiceButton, thirdChoiceText, choices, 2);
    }

    private void ShowChoice(Button button, Text label, IReadOnlyList<NovelChoice> choices, int index)
    {
        if (index >= choices.Count) return;

        label.text = choices[index].Text;
        button.gameObject.SetActive(true);
    }

    private void HideChoices()
    {
        firstChoiceButton.gameObject.SetActive(false);
        secondChoiceButton.gameObject.SetActive(false);
        thirdChoiceButton.gameObject.SetActive(false);
    }
}
