using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class GameStateTests
{
    private readonly List<VariableModel> created = new List<VariableModel>();
    private GameState state;

    [SetUp]
    public void SetUp() => state = new GameState();

    [TearDown]
    public void TearDown()
    {
        foreach (VariableModel variable in created)
            Object.DestroyImmediate(variable);

        created.Clear();
    }

    private VariableModel Variable(string id, int defaultValue = 0)
    {
        VariableModel variable = ScriptableObject.CreateInstance<VariableModel>();
        JsonUtility.FromJsonOverwrite($"{{\"id\":\"{id}\",\"defaultValue\":{defaultValue}}}", variable);
        created.Add(variable);
        return variable;
    }

    [Test]
    public void Get_UnsetVariable_ReturnsDefault()
        => Assert.AreEqual(5, state.Get(Variable("trust", 5)));

    [Test]
    public void Set_KeepsVariablesSeparate()
    {
        VariableModel timur = Variable("timur_points");
        VariableModel emir = Variable("emir_points");

        state.Set(timur, 2);
        state.Set(emir, 1);
        state.Set(timur, 3);

        Assert.AreEqual(3, state.Get(timur));
        Assert.AreEqual(1, state.Get(emir));
    }

    [Test]
    public void Set_WithoutOptions_AllowsNegativeValues()
    {
        VariableModel points = Variable("timur_points");

        new Effect(points, EffectOperation.Add, -2).Apply(state);

        Assert.AreEqual(-2, state.Get(points));
    }

    [TestCase(-1, 0)]
    [TestCase(3, 2)]
    public void Set_OutsideOptions_ClampsAndLogsError(int value, int expected)
    {
        VariableModel faculty = Variable("faculty");
        JsonUtility.FromJsonOverwrite("{\"optionNames\":[\"AUCA\",\"MED\",\"LINGUISTICS\"]}", faculty);
        LogAssert.Expect(LogType.Error, new Regex("not an option"));

        state.Set(faculty, value);

        Assert.AreEqual(expected, state.Get(faculty));
    }

    [Test]
    public void Effect_AddStartsFromDefault_AndSetReplaces()
    {
        VariableModel trust = Variable("trust", 5);

        new Effect(trust, EffectOperation.Add, 2).Apply(state);
        Assert.AreEqual(7, state.Get(trust));

        new Effect(trust, EffectOperation.Set, 1).Apply(state);
        Assert.AreEqual(1, state.Get(trust));
    }

    [TestCase(ComparisonType.Equal, 3, true)]
    [TestCase(ComparisonType.Equal, 2, false)]
    [TestCase(ComparisonType.NotEqual, 2, true)]
    [TestCase(ComparisonType.AtLeast, 3, true)]
    [TestCase(ComparisonType.AtLeast, 4, false)]
    [TestCase(ComparisonType.Below, 4, true)]
    [TestCase(ComparisonType.Below, 3, false)]
    public void Condition_Compares(ComparisonType comparison, int value, bool expected)
    {
        VariableModel points = Variable("timur_points", 3);

        Assert.AreEqual(expected, new Condition(points, comparison, value).IsMet(state));
    }

    [Test]
    public void AreAllMet_RequiresEveryCondition()
    {
        VariableModel points = Variable("timur_points", 3);
        Condition met = new Condition(points, ComparisonType.AtLeast, 1);
        Condition unmet = new Condition(points, ComparisonType.AtLeast, 9);

        Assert.IsTrue(Condition.AreAllMet(null, state));
        Assert.IsTrue(Condition.AreAllMet(new[] { met }, state));
        Assert.IsFalse(Condition.AreAllMet(new[] { met, unmet }, state));
    }

    [Test]
    public void Condition_WithoutVariable_LogsErrorAndIsNotMet()
    {
        LogAssert.Expect(LogType.Error, new Regex("no variable"));

        Assert.IsFalse(default(Condition).IsMet(state));
    }

    [Test]
    public void PlayerName_BlankFallsBackToDefault()
    {
        Assert.AreEqual(GameState.DefaultPlayerName, state.PlayerName);

        state.SetPlayerName("   ");
        Assert.AreEqual(GameState.DefaultPlayerName, state.PlayerName);

        state.SetPlayerName(" Алия ");
        Assert.AreEqual("Алия", state.PlayerName);
    }

    [Test]
    public void State_SurvivesJsonRoundTrip()
    {
        VariableModel points = Variable("timur_points");
        state.Set(points, 4);
        state.SetPlayerName("Алия");
        state.SetCurrentNodeId("node-1");

        GameState loaded = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));

        Assert.AreEqual(4, loaded.Get(points));
        Assert.AreEqual("Алия", loaded.PlayerName);
        Assert.AreEqual("node-1", loaded.CurrentNodeId);
    }
}
