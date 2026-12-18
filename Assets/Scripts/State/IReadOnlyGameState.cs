public interface IReadOnlyGameState
{
    string PlayerName { get; }
    string CurrentNodeId { get; }

    int Get(VariableModel variable);
}
