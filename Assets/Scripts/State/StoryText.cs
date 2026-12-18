// Fills tokens in story text. Use {name} only where the name stays in the nominative:
// a custom name cannot be declined reliably.
public static class StoryText
{
    public const string NameToken = "{name}";

    public static string Format(string text, IReadOnlyGameState state)
        => string.IsNullOrEmpty(text) ? string.Empty : text.Replace(NameToken, state.PlayerName);
}
