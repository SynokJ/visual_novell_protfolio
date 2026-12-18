public class NovelBranchNodeView : NovelBaseNodeView
{
    public NovelInterestBranchModel Model { get; private set; }

    public override AbstractNovelGraphNodeModel GraphModel => Model;

    public NovelBranchNodeView(NovelInterestBranchModel model)
    {
        Model = model;
        title = model.name;

        CreateInputPort();
        AddInfoLabel($"Interest threshold: {model.Threshold}");
        AddInfoLabel("Type: Interest Branch", 6);
        CreateOutputPort($"At or above {model.Threshold}", "atOrAboveModel", typeof(AbstractNovelGraphNodeModel));
        CreateOutputPort($"Below {model.Threshold}", "belowModel", typeof(AbstractNovelGraphNodeModel));

        RefreshExpandedState();
        RefreshPorts();
    }
}
