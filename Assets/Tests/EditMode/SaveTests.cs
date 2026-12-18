using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class SaveTests
{
    // A separate key, so running tests never touches a real save.
    private const string TEST_KEY = "GAME_SAVE_DATA_TEST";

    private PlayerPrefsGameSaveStorage storage;

    [SetUp]
    public void SetUp()
    {
        PlayerPrefs.DeleteKey(TEST_KEY);
        storage = new PlayerPrefsGameSaveStorage(TEST_KEY);
    }

    [TearDown]
    public void TearDown() => PlayerPrefs.DeleteKey(TEST_KEY);

    [Test]
    public void TryLoad_WithoutSave_ReturnsFalse()
    {
        Assert.IsFalse(storage.HasSave);
        Assert.IsFalse(storage.TryLoad(out _));
    }

    [Test]
    public void Save_ThenLoad_RestoresState()
    {
        GameState state = new GameState();
        state.SetPlayerName("Алия");
        state.SetCurrentNodeId("abc");

        storage.Save(state);

        Assert.IsTrue(storage.TryLoad(out GameState loaded));
        Assert.AreEqual("Алия", loaded.PlayerName);
        Assert.AreEqual("abc", loaded.CurrentNodeId);
    }

    [Test]
    public void LaunchRequest_IsConsumedOnce()
    {
        LaunchRequest.RequestContinue();

        Assert.IsTrue(LaunchRequest.ConsumeContinue());
        Assert.IsFalse(LaunchRequest.ConsumeContinue());
    }

    [Test]
    public void EveryStoryNode_HasItsOwnIdAndCanBeFound()
    {
        var ids = new HashSet<string>();

        foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/Resources/SOs" }))
        {
            var node = AssetDatabase.LoadAssetAtPath<AbstractNovelGraphNodeModel>(AssetDatabase.GUIDToAssetPath(guid));
            if (node == null) continue;

            Assert.AreEqual(guid, node.Id, node.name);
            Assert.IsTrue(ids.Add(node.Id), node.name);
            Assert.AreSame(node, NovelNodeLibrary.Find(node.Id), node.name);
        }

        Assert.IsNotEmpty(ids);
    }
}
