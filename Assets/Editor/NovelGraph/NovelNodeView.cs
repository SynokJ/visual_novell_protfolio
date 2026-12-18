using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class NovelNodeView : NovelBaseNodeView
{
    public AbstractNovelItemModel Model { get; private set; }

    public override AbstractNovelGraphNodeModel GraphModel => Model;

    public NovelNodeView(AbstractNovelItemModel model)
    {
        Model = model;

        title = model.name;

        ApplyNodeColor(model.EditorNodeColor);

        CreateInputPort();
        CreateMainInfo();

        if (model is NovelItemSimpleModel)
        {
            CreateOutputPort("Next", "nextModel", typeof(AbstractNovelGraphNodeModel));
            CreateOutputPort("Transition", "chapterTransitionModel", typeof(NovelChapterTransitionModel));
        }
        else if (model is NovelItemChoiceableModel choiceableModel)
        {
            CreateOutputPort($"1: {choiceableModel.FirstChoiceText}", "firstChoiceModel", typeof(AbstractNovelGraphNodeModel));
            CreateOutputPort($"2: {choiceableModel.SecondChoiceText}", "secondChoiceModel", typeof(AbstractNovelGraphNodeModel));
            CreateOutputPort($"3: {choiceableModel.ThirdChoiceText}", "thirdChoiceModel", typeof(AbstractNovelGraphNodeModel));
        }

        RefreshExpandedState();
        RefreshPorts();
    }

    private void ApplyNodeColor(Color color)
    {
        titleContainer.style.backgroundColor = color;

        style.borderTopColor = color;
        style.borderBottomColor = color;
        style.borderLeftColor = color;
        style.borderRightColor = color;

        style.borderTopWidth = 2;
        style.borderBottomWidth = 2;
        style.borderLeftWidth = 2;
        style.borderRightWidth = 2;

        Color textColor = GetReadableTextColor(color);

        Label titleLabel = titleContainer.Q<Label>();
        if (titleLabel != null)
        {
            titleLabel.style.color = textColor;
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        }
    }

    private Color GetReadableTextColor(Color backgroundColor)
    {
        float brightness =
            backgroundColor.r * 0.299f +
            backgroundColor.g * 0.587f +
            backgroundColor.b * 0.114f;

        return brightness > 0.55f ? Color.black : Color.white;
    }

    private void CreateMainInfo()
    {
        AddInfoLabel($"Name: {Model.NameText}");
        AddInfoLabel($"Text: {Model.SpeachText}", 6);
        AddInfoLabel($"Type: {Model.GetType().Name}", 6);
    }
}
