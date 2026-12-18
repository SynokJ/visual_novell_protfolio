using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NovelChoice
{
    public string Text => text;
    public IReadOnlyList<Effect> Effects => effects;
    public AbstractNovelGraphNodeModel Target => target;

    [SerializeField] private string text = default;
    [Tooltip("The choice is offered only when all of these are true.")]
    [SerializeField] private List<Condition> showIf = new List<Condition>();
    [SerializeField] private List<Effect> effects = new List<Effect>();
    [SerializeField] private AbstractNovelGraphNodeModel target = default;

    public bool IsAvailable(IReadOnlyGameState state)
        => Condition.AreAllMet(showIf, state);
}
