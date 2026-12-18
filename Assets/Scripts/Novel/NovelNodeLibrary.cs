using UnityEngine;

public static class NovelNodeLibrary
{
    // Every story node lives under Resources/SOs, so no separate registry has to be maintained.
    private const string NODES_PATH = "SOs";

    public static AbstractNovelGraphNodeModel Find(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        foreach (AbstractNovelGraphNodeModel node in Resources.LoadAll<AbstractNovelGraphNodeModel>(NODES_PATH))
            if (node.Id == id)
                return node;

        return null;
    }
}
