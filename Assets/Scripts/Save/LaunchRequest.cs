// Carries what the menu asked for into the game scene. Each request is read once.
public static class LaunchRequest
{
    private static bool continueRequested;
    private static NewGameSettings newGame;

    public static void RequestContinue()
    {
        continueRequested = true;
        newGame = null;
    }

    public static void RequestNewGame(NewGameSettings settings)
    {
        newGame = settings;
        continueRequested = false;
    }

    public static bool ConsumeContinue()
    {
        bool requested = continueRequested;
        continueRequested = false;
        return requested;
    }

    // Null when the game scene was not opened from the start screen.
    public static NewGameSettings ConsumeNewGame()
    {
        NewGameSettings settings = newGame;
        newGame = null;
        return settings;
    }
}
