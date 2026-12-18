using System;
using System.Collections.Generic;
using UnityEngine;

public enum ComparisonType
{
    Equal,
    NotEqual,
    AtLeast,
    Below
}

[Serializable]
public struct Condition
{
    [SerializeField] private VariableModel variable;
    [SerializeField] private ComparisonType comparison;
    [SerializeField] private int value;

    public Condition(VariableModel variable, ComparisonType comparison, int value)
    {
        this.variable = variable;
        this.comparison = comparison;
        this.value = value;
    }

    public override string ToString()
        => $"{(variable != null ? variable.Id : "<none>")} {comparison} {value}";

    public bool IsMet(IReadOnlyGameState state)
    {
        if (variable == null)
        {
            Debug.LogError("Condition has no variable assigned.");
            return false;
        }

        int current = state.Get(variable);

        switch (comparison)
        {
            case ComparisonType.Equal: return current == value;
            case ComparisonType.NotEqual: return current != value;
            case ComparisonType.AtLeast: return current >= value;
            case ComparisonType.Below: return current < value;
            default:
                Debug.LogError($"Unknown comparison: {comparison}");
                return false;
        }
    }

    // An empty or missing list means there is nothing to block on.
    public static bool AreAllMet(IReadOnlyList<Condition> conditions, IReadOnlyGameState state)
    {
        if (conditions == null) return true;

        for (int i = 0; i < conditions.Count; i++)
            if (!conditions[i].IsMet(state))
                return false;

        return true;
    }
}
