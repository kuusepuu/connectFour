using BLL;

namespace MenuSystem;

public static class MenuState
{
    public static GameConfiguration CurrentConfig { get; private set; } =  new GameConfiguration();
    
    public static void UpdateGameConfiguration(GameConfiguration config)
    {
        CurrentConfig = config;
    }

}