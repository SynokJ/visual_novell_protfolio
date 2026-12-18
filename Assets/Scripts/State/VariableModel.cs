using System.Collections.Generic;
using UnityEngine;

// Describes one story variable. Never changed during play; live values are kept in GameState.
[CreateAssetMenu(fileName = nameof(VariableModel), menuName = "SOs/Variables/" + nameof(VariableModel))]
public class VariableModel : ScriptableObject
{
    public string Id => id;
    public int DefaultValue => defaultValue;
    public IReadOnlyList<string> OptionNames => optionNames;

    [Tooltip("Key used in save files. Do not change once players have saves.")]
    [SerializeField] protected string id = default;
    [SerializeField] protected int defaultValue = default;
    [Tooltip("Optional labels for values 0, 1, 2... such as faculties.")]
    [SerializeField] protected string[] optionNames = new string[0];
}
