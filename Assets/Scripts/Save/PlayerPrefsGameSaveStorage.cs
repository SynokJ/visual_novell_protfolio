using System;
using UnityEngine;

// One save slot, kept in PlayerPrefs so it also works in web builds.
public class PlayerPrefsGameSaveStorage : IGameSaveStorage
{
    public const string DefaultKey = "GAME_SAVE_DATA";

    private readonly string key;

    public PlayerPrefsGameSaveStorage(string key = DefaultKey)
        => this.key = key;

    public bool HasSave => PlayerPrefs.HasKey(key);

    public void Save(GameState state)
    {
        PlayerPrefs.SetString(key, JsonUtility.ToJson(state));
        PlayerPrefs.Save();
    }

    public bool TryLoad(out GameState state)
    {
        state = null;

        if (!HasSave) return false;

        try
        {
            state = JsonUtility.FromJson<GameState>(PlayerPrefs.GetString(key));
        }
        catch (ArgumentException exception)
        {
            Debug.LogError($"Save data is damaged: {exception.Message}");
        }

        return state != null;
    }
}
