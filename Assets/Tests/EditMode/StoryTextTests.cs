using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;

public class StoryTextTests
{
    [Test]
    public void Format_ReplacesEveryToken()
    {
        GameState state = new GameState();
        state.SetPlayerName("Алия");

        Assert.AreEqual("Алия, это ты? Алия!", StoryText.Format("{name}, это ты? {name}!", state));
    }

    [Test]
    public void Format_WithoutName_UsesDefault()
        => Assert.AreEqual(GameState.DefaultPlayerName + ":", StoryText.Format("{name}:", new GameState()));

    // A typed-in name would ignore the player's choice, including its declined forms.
    [Test]
    public void StoryAssets_DoNotTypeTheDefaultName()
    {
        Regex typedName = new Regex("Айк[аиуе]");

        foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/Resources/SOs" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AbstractNovelGraphNodeModel node = AssetDatabase.LoadAssetAtPath<AbstractNovelGraphNodeModel>(path);
            if (node == null) continue;

            SerializedProperty property = new SerializedObject(node).GetIterator();

            while (property.Next(true))
                if (property.propertyType == SerializedPropertyType.String && property.name != "m_Name")
                    Assert.IsFalse(typedName.IsMatch(property.stringValue), $"{node.name}: {property.stringValue}");
        }
    }
}
