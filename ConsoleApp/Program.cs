using ConsoleApp;
using MenuSystem;


// ---------------------------
// Settings Menu
// ---------------------------
var settingsMenu = new Menu("Settings Menu", EMenuLevel.First);

settingsMenu.AddMenuItem("1", "Change Volume", () =>
{
    Console.WriteLine("Volume changed!");
    Console.ReadLine();
    return "";
});

settingsMenu.AddMenuItem("2", "Change Player Color", PlayerColorMenu.Create().Run);

settingsMenu.AddMenuItem("3", "Board Setup", BoardSetupMenu.Create().Run);


// ---------------------------
// Root Menu
// ---------------------------
var rootMenu = new Menu("Connect 4 Main Menu", EMenuLevel.Root);

rootMenu.AddMenuItem("1", "Play Game!", () =>
{
    var controller = new GameController(MenuState.CurrentConfig);
    controller.GameLoop();
    return ""; // returns to menu after game
});

rootMenu.AddMenuItem("2", "Settings", settingsMenu.Run);

rootMenu.Run();
Console.WriteLine("Finished");