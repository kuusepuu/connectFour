using BLL;
using ConsoleApp;
using ConsoleUI;          // ✅ For ConsoleSelector etc.
using DataAccessLayer;    // ✅ For repositories
using MenuSystem;

// ---------------------------
// Create default configuration
// ---------------------------
var config = new GameConfiguration();

// Create repositories (can later be swapped for DB ones)
var configRepo = new ConfigRepositoryJson();
var sessionRepo = new SessionRepositoryJson();

// ---------------------------
// Configuration Menu
// ---------------------------
var configMenu = GameConfigurationMenu.Create(
    config,
    configRepo,
    ConsoleBoardSelector.EnterName,                // Input for config name
    ConsoleBoardSelector.ArrowAdjust,              // Arrow-based numeric adjuster
    playerNum => ConsoleColorSelector.ChooseColor(config, playerNum),  // Color chooser
    list => ConsoleSelector.SelectFromList(list, "Select Configuration")   // Interactive selection
);

// ---------------------------
// Root Menu
// ---------------------------
var rootMenu = new Menu("Connect 4 Main Menu", EMenuLevel.Root);

rootMenu.AddMenuItem("Play New Game!", () =>
{
    var session = new GameSession(config);
    var controller = new GameController(session);
    controller.GameLoop();
    return "";
});

rootMenu.AddMenuItem("Play Saved Game", () =>
{
    var playSavedMenu = new Menu("Play Saved Games", EMenuLevel.First);

    foreach (var save in sessionRepo.List())
    {
        playSavedMenu.AddMenuItem(save, () =>
        {
            var loaded = sessionRepo.Load(save);
            var controller = new GameController(loaded);
            controller.GameLoop();
            return "";
        });
    }

    return playSavedMenu.Run();
});

rootMenu.AddMenuItem("Delete Saved Game", () =>
{
    var deleteMenu = new Menu("Delete Saved Games", EMenuLevel.First);

    foreach (var save in sessionRepo.List())
    {
        deleteMenu.AddMenuItem(save, () =>
        {
            sessionRepo.Delete(save);
            return "ROOT"; // returns to Delete Saved Games menu
        });
    }

    return deleteMenu.Run();
});

rootMenu.AddMenuItem("Configure Game", configMenu.Run);   // Launch configuration system



rootMenu.Run();
Console.WriteLine("Finished");
