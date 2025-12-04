namespace BLL;

public static class ColorConfigurator
{
    private static readonly EPlayerColors[] AllColors =
        Enum.GetValues<EPlayerColors>();

    // Get valid colors for a player, excluding the other player's color
    public static IEnumerable<EPlayerColors> GetAvailableColors(GameConfiguration config, int playerNumber)
    {
        var otherColor = playerNumber == 1
            ? config.Player2Color
            : config.Player1Color;

        return AllColors.Except(new[] { otherColor });
    }

}