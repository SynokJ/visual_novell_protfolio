using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;

public abstract class NovelBaseNodeView : Node
{
    public abstract AbstractNovelGraphNodeModel GraphModel { get; }
    public Port InputPort { get; private set; }

    public IEnumerable<Port> OutputPorts => outputContainer.Children().OfType<Port>();

    protected NovelBaseNodeView()
    {
        // Deleting a node would also delete its edges, which clears the links saved in the assets.
        capabilities &= ~Capabilities.Deletable;
    }

    // Port types drive which connections are allowed, see NovelGraphView.GetCompatiblePorts.
    protected void CreateInputPort()
    {
        InputPort = InstantiatePort(
            Orientation.Horizontal,
            Direction.Input,
            Port.Capacity.Multi,
            GraphModel.GetType()
        );

        InputPort.portName = "Input";
        inputContainer.Add(InputPort);
    }

    protected void CreateOutputPort(string portLabel, string fieldName, Type targetType)
    {
        Port outputPort = InstantiatePort(
            Orientation.Horizontal,
            Direction.Output,
            Port.Capacity.Single,
            targetType
        );

        outputPort.portName = portLabel;
        outputPort.userData = fieldName;

        outputContainer.Add(outputPort);
    }

    protected void AddInfoLabel(string text, float marginTop = 0f)
    {
        Label label = new Label(text);
        label.style.whiteSpace = WhiteSpace.Normal;
        label.style.marginTop = marginTop;
        mainContainer.Add(label);
    }
}
