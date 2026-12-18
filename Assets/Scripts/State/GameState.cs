using System;
using System.Collections.Generic;
using UnityEngine;

// Everything that changes during play. Plain class so it can be saved with JsonUtility and tested without a scene.
[Serializable]
public class GameState : IReadOnlyGameState
{
    public const string DefaultPlayerName = "Айка";

    public string PlayerName => string.IsNullOrEmpty(playerName) ? DefaultPlayerName : playerName;
    public string CurrentNodeId => currentNodeId;

    [SerializeField] private string playerName = default;
    [SerializeField] private string currentNodeId = default;
    [SerializeField] private List<VariableValue> values = new List<VariableValue>();

    public GameState Clone()
        => JsonUtility.FromJson<GameState>(JsonUtility.ToJson(this));

    public void SetPlayerName(string value)
        => playerName = value?.Trim();

    public void SetCurrentNodeId(string value)
        => currentNodeId = value;

    public int Get(VariableModel variable)
    {
        if (!IsValid(variable)) return 0;

        VariableValue stored = Find(variable.Id);
        return stored != null ? stored.value : variable.DefaultValue;
    }

    public void Set(VariableModel variable, int value)
    {
        if (!IsValid(variable)) return;

        value = Limit(variable, value);

        VariableValue stored = Find(variable.Id);

        if (stored != null)
            stored.value = value;
        else
            values.Add(new VariableValue { id = variable.Id, value = value });
    }

    // Every write passes through here, so this is the one place to restrict values.
    private static int Limit(VariableModel variable, int value)
    {
        int optionCount = variable.OptionNames?.Count ?? 0;

        // Plain numbers such as points are unbounded and may go negative.
        if (optionCount == 0) return value;

        int limited = Mathf.Clamp(value, 0, optionCount - 1);

        if (limited != value)
            Debug.LogError($"GameState: {value} is not an option of '{variable.Id}', stored {limited}.", variable);

        return limited;
    }

    private VariableValue Find(string id)
        => values.Find(item => item.id == id);

    private static bool IsValid(VariableModel variable)
    {
        if (variable != null && !string.IsNullOrEmpty(variable.Id)) return true;

        Debug.LogError(variable == null
            ? "GameState: variable is not assigned."
            : $"GameState: variable '{variable.name}' has no id.", variable);
        return false;
    }

    [Serializable]
    private class VariableValue
    {
        public string id;
        public int value;
    }
}
