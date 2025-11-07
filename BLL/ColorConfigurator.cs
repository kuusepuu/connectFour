namespace BLL;

public static class ColorConfigurator
{
    //TODO: switch out for enum
    private static readonly string[] AllColors =
        { "Red", "Yellow", "Green", "Blue", "Cyan", "Magenta", "White" };

    // Get valid colors for a player, excluding the other player's color
    public static IEnumerable<string> GetAvailableColors(GameConfiguration config, int playerNumber)
    {
        string otherColor = playerNumber == 1
            ? config.Player2Color
            : config.Player1Color;

        return AllColors.Except(new[] { otherColor });
    }
    //unneccessary
    public static void SetPlayerColor(GameConfiguration config, int playerNumber, string colorName)
    {
        if (playerNumber == 1) config.Player1Color = colorName;
        else config.Player2Color = colorName;
    }
}