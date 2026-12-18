using UnityEngine;

public abstract class AbstractNovelGraphNodeModel : ScriptableObject
{
    public string Id => id;
    public Color EditorNodeColor => editorNodeColor;

    // The asset GUID: it survives renames and moves, and save files point to it.
    [SerializeField, HideInInspector] private string id = default;

    [Space, Header("Editor Settings")]
    [SerializeField] protected Color editorNodeColor = new Color(0.22f, 0.22f, 0.22f, 1f);

    public abstract void Enter(INovelFlow flow);

#if UNITY_EDITOR
    // Also repairs the id of a duplicated asset, which would otherwise copy the original's.
    protected virtual void OnValidate()
    {
        string path = UnityEditor.AssetDatabase.GetAssetPath(this);
        if (string.IsNullOrEmpty(path)) return;

        string guid = UnityEditor.AssetDatabase.AssetPathToGUID(path);
        if (id == guid) return;

        id = guid;
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
