public class NovelBranchNodeView : NovelBaseNodeView
{
    public NovelConditionBranchModel Model { get; private set; }

    public override AbstractNovelGraphNodeModel GraphModel => Model;

    public NovelBranchNodeView(NovelConditionBranchModel model)
    {
        Model = model;
        title = model.name;

        CreateInputPort();
        AddInfoLabel("Type: Condition Branch");

        for (int i = 0; i < model.Cases.Count; i++)
        {
            string label = string.Join(" and ", model.Cases[i].Conditions);
            CreateOutputPort(label, $"cases.Array.data[{i}].target", typeof(AbstractNovelGraphNodeModel));
        }

        CreateOutputPort("Otherwise", "fallbackModel", typeof(AbstractNovelGraphNodeModel));

        RefreshExpandedState();
        RefreshPorts();
    }
}
