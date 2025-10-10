namespace BLL;

public static class GameState
{
    public static GameConfiguration CurrentConfig { get; private set; } =  new GameConfiguration();
    
    //for changing the whole current config at once
    public static void UpdateGameConfiguration(GameConfiguration config)
    {
        CurrentConfig = config;
    }

}