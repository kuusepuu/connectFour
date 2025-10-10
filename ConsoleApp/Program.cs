using BLL;
using ConsoleApp;
using MenuSystem;



// ---------------------------
// Settings Menu
// ---------------------------
var settingsMenu = new Menu("Settings Menu", EMenuLevel.First);

settingsMenu.AddMenuItem("Change Volume", () =>
{
    Console.WriteLine("Volume changed!");
    Console.ReadLine();
    return "";
});

settingsMenu.AddMenuItem( "Change Player Color", PlayerColorMenu.Create().Run);

settingsMenu.AddMenuItem("Board Setup", BoardSetupMenu.Create().Run);


// ---------------------------
// Root Menu
// ---------------------------
var rootMenu = new Menu("Connect 4 Main Menu", EMenuLevel.Root);

rootMenu.AddMenuItem("Play Game!", () =>
{
    var controller = new GameController(GameState.CurrentConfig);
    controller.GameLoop();
    return ""; // returns to menu after game
});

rootMenu.AddMenuItem("Settings", settingsMenu.Run);

rootMenu.Run();
Console.WriteLine("Finished");