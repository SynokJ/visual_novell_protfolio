// Carries the menu's "Continue" intent into the game scene.
public static class LaunchRequest
{
    private static bool continueRequested;

    public static void RequestContinue()
        => continueRequested = true;

    // Reading clears it, so a later New Game starts from the beginning.
    public static bool ConsumeContinue()
    {
        bool requested = continueRequested;
        continueRequested = false;
        return requested;
    }
}
