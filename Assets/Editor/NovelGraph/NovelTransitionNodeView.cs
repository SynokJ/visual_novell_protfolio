using UnityEditor.Experimental.GraphView;

public class NovelTransitionNodeView : NovelBaseNodeView
{
    public NovelChapterTransitionModel Model { get; private set; }

    public override AbstractNovelGraphNodeModel GraphModel => Model;

    public NovelTransitionNodeView(NovelChapterTransitionModel model)
    {
        Model = model;
        title = model.name;

        CreateInputPort();
        CreateMainInfo();
        CreateOutputPort("Start Novel", "startNovelModel", typeof(AbstractNovelItemModel));

        RefreshExpandedState();
        RefreshPorts();
    }

    private void CreateMainInfo()
    {
        AddInfoLabel($"Chapter: {Model.ChapterTitle}");
        AddInfoLabel("Type: Chapter Transition", 6);
    }
}
