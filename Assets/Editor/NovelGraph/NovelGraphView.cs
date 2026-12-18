using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;

public class NovelGraphView : GraphView
{
    // Keyed by asset path: the models override Equals and GetHashCode, so they are unsafe as keys.
    private readonly Dictionary<string, NovelBaseNodeView> nodeViews = new();

    public NovelGraphView()
    {
        SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new SelectionDragger());
        this.AddManipulator(new RectangleSelector());

        AddGridBackground();

        graphViewChanged += OnGraphViewChanged;
    }

    private void AddGridBackground()
    {
        GridBackground grid = new GridBackground();
        Insert(0, grid);
        grid.StretchToParentSize();
    }

    public void LoadExistingNovelItems()
    {
        graphViewChanged -= OnGraphViewChanged;

        foreach (Edge edge in edges.ToList())
            RemoveElement(edge);

        foreach (Node node in nodes.ToList())
            RemoveElement(node);

        nodeViews.Clear();

        List<AbstractNovelGraphNodeModel> models = LoadAllModels();

        for (int i = 0; i < models.Count; i++)
        {
            NovelBaseNodeView nodeView = CreateNodeView(models[i]);

            if (nodeView == null)
            {
                Debug.LogError($"No node view for {models[i].GetType().Name}: {models[i].name}");
                continue;
            }

            nodeView.SetPosition(GetSavedPosition(models[i], i));
            AddElement(nodeView);
            nodeViews[AssetDatabase.GetAssetPath(models[i])] = nodeView;
        }

        GenerateLinks();

        graphViewChanged += OnGraphViewChanged;
    }

    private static List<AbstractNovelGraphNodeModel> LoadAllModels()
    {
        return TypeCache.GetTypesDerivedFrom<AbstractNovelGraphNodeModel>()
            .Where(type => !type.IsAbstract)
            .SelectMany(type => AssetDatabase.FindAssets($"t:{type.Name}"))
            .Distinct()
            .Select(AssetDatabase.GUIDToAssetPath)
            .OrderBy(path => path)
            .Select(AssetDatabase.LoadAssetAtPath<AbstractNovelGraphNodeModel>)
            .Where(model => model != null)
            .ToList();
    }

    private static NovelBaseNodeView CreateNodeView(AbstractNovelGraphNodeModel model)
    {
        return model switch
        {
            AbstractNovelItemModel item => new NovelNodeView(item),
            NovelChapterTransitionModel transition => new NovelTransitionNodeView(transition),
            NovelConditionBranchModel branch => new NovelBranchNodeView(branch),
            _ => null
        };
    }

    private void GenerateLinks()
    {
        foreach (NovelBaseNodeView sourceNode in nodeViews.Values)
        {
            foreach (Port outputPort in sourceNode.OutputPorts)
            {
                AbstractNovelGraphNodeModel target = GetReference(sourceNode.GraphModel, (string)outputPort.userData);

                if (target == null)
                    continue;

                if (!nodeViews.TryGetValue(AssetDatabase.GetAssetPath(target), out NovelBaseNodeView targetNode))
                {
                    Debug.LogError($"Target node not found in graph: {sourceNode.GraphModel.name} -> {target.name}");
                    continue;
                }

                AddElement(outputPort.ConnectTo(targetNode.InputPort));
            }
        }
    }

    private GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange)
    {
        if (graphViewChange.movedElements != null)
        {
            foreach (NovelBaseNodeView movedNode in graphViewChange.movedElements.OfType<NovelBaseNodeView>())
                SavePosition(movedNode);
        }

        if (graphViewChange.edgesToCreate != null)
        {
            foreach (Edge edge in graphViewChange.edgesToCreate)
            {
                if (edge.output.node is NovelBaseNodeView source && edge.input.node is NovelBaseNodeView target)
                    SetReference(source.GraphModel, (string)edge.output.userData, target.GraphModel);
            }
        }

        if (graphViewChange.elementsToRemove != null)
        {
            foreach (Edge edge in graphViewChange.elementsToRemove.OfType<Edge>())
            {
                if (edge.output?.node is NovelBaseNodeView source && edge.input?.node is NovelBaseNodeView target)
                {
                    string fieldName = (string)edge.output.userData;

                    // Skip if the field was already re-pointed by a new edge.
                    if (GetReference(source.GraphModel, fieldName) == target.GraphModel)
                        SetReference(source.GraphModel, fieldName, null);
                }
            }
        }

        return graphViewChange;
    }

    private static AbstractNovelGraphNodeModel GetReference(AbstractNovelGraphNodeModel source, string fieldName)
    {
        SerializedProperty property = new SerializedObject(source).FindProperty(fieldName);

        if (property == null)
        {
            Debug.LogError($"Field not found: {fieldName} on {source.name}");
            return null;
        }

        return property.objectReferenceValue as AbstractNovelGraphNodeModel;
    }

    private static void SetReference(AbstractNovelGraphNodeModel source, string fieldName, AbstractNovelGraphNodeModel target)
    {
        SerializedObject serializedObject = new SerializedObject(source);
        SerializedProperty property = serializedObject.FindProperty(fieldName);

        if (property == null)
        {
            Debug.LogError($"Field not found: {fieldName} on {source.name}");
            return;
        }

        property.objectReferenceValue = target;
        serializedObject.ApplyModifiedProperties();
        AssetDatabase.SaveAssetIfDirty(source);
    }

    // Transitions keep their own key prefix so layouts saved earlier are not lost.
    private static string GetPositionKey(AbstractNovelGraphNodeModel model)
    {
        string prefix = model is NovelChapterTransitionModel
            ? "NovelGraph_NodeTransitionPosition_"
            : "NovelGraph_NodePosition_";

        return prefix + AssetDatabase.GetAssetPath(model);
    }

    private static Rect GetSavedPosition(AbstractNovelGraphNodeModel model, int index)
    {
        string key = GetPositionKey(model);

        if (EditorPrefs.HasKey(key + "_x") && EditorPrefs.HasKey(key + "_y"))
            return new Rect(EditorPrefs.GetFloat(key + "_x"), EditorPrefs.GetFloat(key + "_y"), 280, 180);

        return new Rect(100 + (index % 4) * 330, 100 + (index / 4) * 260, 280, 180);
    }

    private static void SavePosition(NovelBaseNodeView nodeView)
    {
        Rect position = nodeView.GetPosition();
        string key = GetPositionKey(nodeView.GraphModel);

        EditorPrefs.SetFloat(key + "_x", position.x);
        EditorPrefs.SetFloat(key + "_y", position.y);
    }

    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
        return ports.ToList().Where(port =>
        {
            if (port.node == startPort.node || port.direction == startPort.direction)
                return false;

            Port output = startPort.direction == Direction.Output ? startPort : port;
            Port input = output == startPort ? port : startPort;

            return output.portType.IsAssignableFrom(input.portType);
        }).ToList();
    }
}
