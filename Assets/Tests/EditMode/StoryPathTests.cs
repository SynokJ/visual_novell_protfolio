using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// Walks the real story assets for every faculty, picking choices at random.
public class StoryPathTests
{
    private const string START = "Assets/Resources/SOs/Gates/Gate_Faculty.asset";
    private const int RUNS = 200;
    private const int MAX_STEPS = 2000;

    private static VariableModel Variable(string id)
        => Resources.Load<VariableModel>("SOs/Variables/" + id);

    private class Walker : INovelFlow
    {
        public readonly GameState Save = new GameState();
        public readonly List<string> Visited = new List<string>();
        public IReadOnlyGameState State => Save;

        private readonly System.Random random;
        private AbstractNovelGraphNodeModel next;

        public Walker(int seed) => random = new System.Random(seed);

        public void Run(AbstractNovelGraphNodeModel node)
        {
            for (int step = 0; node != null; step++)
            {
                Assert.Less(step, MAX_STEPS, "story loops at " + node.name);
                Visited.Add(node.name);
                next = null;
                node.Enter(this);
                node = next;
            }
        }

        public void Apply(IReadOnlyList<Effect> effects)
        {
            foreach (Effect effect in effects)
                effect.Apply(Save);
        }

        public void ShowLine(AbstractNovelItemModel line, AbstractNovelGraphNodeModel following) => next = following;

        public void ShowChapter(NovelChapterTransitionModel chapter)
        {
            Assert.IsNotNull(chapter.StartNovelModel, chapter.name);
            next = chapter.StartNovelModel;
        }

        public void Redirect(AbstractNovelGraphNodeModel target)
        {
            Assert.IsNotNull(target, "branch without target after " + Visited[Visited.Count - 1]);
            next = target;
        }

        public void ShowChoices(AbstractNovelItemModel line, IReadOnlyList<NovelChoice> choices)
        {
            Assert.That(choices.Count, Is.InRange(1, 3), line.name);
            NovelChoice choice = choices[random.Next(choices.Count)];
            Assert.IsNotNull(choice.Target, line.name);
            Apply(choice.Effects);
            next = choice.Target;
        }
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void EveryFaculty_MeetsEveryone_AndReachesTheEveningsEnd(int faculty)
    {
        var start = AssetDatabase.LoadAssetAtPath<AbstractNovelGraphNodeModel>(START);
        Assert.IsNotNull(start);

        for (int seed = 0; seed < RUNS; seed++)
        {
            var walker = new Walker(seed);
            walker.Save.Set(Variable("faculty"), faculty);
            walker.Run(start);

            foreach (string flag in new[] { "met_timur", "met_emir", "met_aktan", "met_eldar", "faculty_intro_done" })
                Assert.AreEqual(1, walker.Save.Get(Variable(flag)), $"{flag}, seed {seed}");

            StringAssert.StartsWith("Coffee_End", walker.Visited[walker.Visited.Count - 1]);
            Assert.AreEqual(faculty == 0, walker.Visited.Contains("ThoughtsSpeach_0405"));
            Assert.AreEqual(faculty == 1, walker.Visited.Contains("Med_001"));
            Assert.AreEqual(faculty == 2, walker.Visited.Contains("Ling_001"));
        }
    }
}
