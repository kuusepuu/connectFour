using BLL;
using ConsoleApp;
using MenuSystem;

// ---------------------------
// Create default configuration
// ---------------------------
var config = new GameConfiguration(); // default config, can be modified via settings



// ---------------------------
// Manage saved Games
// ---------------------------

var savedGames = new Menu("Manage Saved Games", EMenuLevel.Deep);

savedGames.AddMenuItem("List Games", () =>
{
    GamePersistence.ListSaves();
    return "";
});

savedGames.AddMenuItem("Delete Games", () =>
{
    GamePersistence.DeleteSave();
    return "";
});



// ---------------------------
// Settings Menu
// ---------------------------
var settingsMenu = new Menu("Settings Menu", EMenuLevel.First);

settingsMenu.AddMenuItem("Configure Game", ConfigureGameMenu.Create(config).Run);

settingsMenu.AddMenuItem("Manage Configurations", () => ManageConfigurationsMenu.Create(config).Run());

settingsMenu.AddMenuItem("Manage Saved Games", savedGames.Run);

// ---------------------------
// Root Menu
// ---------------------------
var rootMenu = new Menu("Connect 4 Main Menu", EMenuLevel.Root);

rootMenu.AddMenuItem("Play New Game!", () =>
{
    // Create a new session using the (possibly modified) configuration
    var session = new GameSession(config);

    // Start the game with the session
    var controller = new GameController(session);
    controller.GameLoop();

    return ""; // returns to menu after game
});

rootMenu.AddMenuItem("Play Saved Game", () =>
{
    var session = GamePersistence.LoadGame();
    if (session != null)
    {
        var controller = new GameController(session);
        controller.GameLoop();
    }
    return "";
});

rootMenu.AddMenuItem("Settings", settingsMenu.Run);

rootMenu.Run();
Console.WriteLine("Finished");