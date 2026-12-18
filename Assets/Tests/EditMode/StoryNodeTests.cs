using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class StoryNodeTests
{
    private const string STORY_FOLDER = "Assets/Resources/SOs";

    private static T[] LoadAll<T>() where T : Object
    {
        string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { STORY_FOLDER });
        return System.Array.ConvertAll(guids, guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
    }

    [Test]
    public void EveryChoice_HasTextAndTarget()
    {
        NovelItemChoiceableModel[] models = LoadAll<NovelItemChoiceableModel>();
        Assert.IsNotEmpty(models);

        foreach (NovelItemChoiceableModel model in models)
        {
            Assert.IsNotEmpty(model.Choices, model.name);

            foreach (NovelChoice choice in model.Choices)
            {
                Assert.IsNotEmpty(choice.Text, model.name);
                Assert.IsNotNull(choice.Target, model.name);
            }
        }
    }

    [Test]
    public void EveryChoiceNode_OffersSomethingInANewGame()
    {
        foreach (NovelItemChoiceableModel model in LoadAll<NovelItemChoiceableModel>())
            Assert.IsNotEmpty(model.GetAvailableChoices(new GameState()), model.name);
    }

    [Test]
    public void EveryBranch_HasTargetsAndResolves()
    {
        NovelConditionBranchModel[] branches = LoadAll<NovelConditionBranchModel>();
        Assert.IsNotEmpty(branches);

        foreach (NovelConditionBranchModel branch in branches)
        {
            Assert.IsNotEmpty(branch.Cases, branch.name);

            foreach (NovelConditionBranchModel.BranchCase branchCase in branch.Cases)
                Assert.IsNotNull(branchCase.Target, branch.name);

            Assert.IsNotNull(branch.Resolve(new GameState()), branch.name);
        }
    }

    [Test]
    public void VariableIds_AreSetAndUnique()
    {
        var ids = new System.Collections.Generic.HashSet<string>();

        foreach (VariableModel variable in LoadAll<VariableModel>())
        {
            Assert.IsNotEmpty(variable.Id, variable.name);
            Assert.IsTrue(ids.Add(variable.Id), $"Duplicate id: {variable.Id}");
        }

        Assert.IsNotEmpty(ids);
    }
}
