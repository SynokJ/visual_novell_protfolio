public interface IGameSaveStorage
{
    bool HasSave { get; }

    void Save(GameState state);
    bool TryLoad(out GameState state);
}
