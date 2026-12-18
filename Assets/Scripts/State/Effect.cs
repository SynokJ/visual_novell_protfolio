using System;
using UnityEngine;

public enum EffectOperation
{
    Set,
    Add
}

[Serializable]
public struct Effect
{
    [SerializeField] private VariableModel variable;
    [SerializeField] private EffectOperation operation;
    [SerializeField] private int value;

    public Effect(VariableModel variable, EffectOperation operation, int value)
    {
        this.variable = variable;
        this.operation = operation;
        this.value = value;
    }

    public void Apply(GameState state)
    {
        if (variable == null)
        {
            Debug.LogError("Effect has no variable assigned.");
            return;
        }

        state.Set(variable, operation == EffectOperation.Add ? state.Get(variable) + value : value);
    }
}
