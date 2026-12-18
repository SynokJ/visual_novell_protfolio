// What the player picked on the start screen.
public class NewGameSettings
{
    public string PlayerName { get; }
    public int Faculty { get; }
    public int Outfit { get; }

    public NewGameSettings(string playerName, int faculty, int outfit)
    {
        PlayerName = playerName;
        Faculty = faculty;
        Outfit = outfit;
    }
}
