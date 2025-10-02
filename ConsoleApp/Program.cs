using MenuSystem;

// ---------------------------
// Level 3 – More Colors Menu
// ---------------------------
var moreColorsMenu = new Menu("More Colors", EMenuLevel.Deep);
moreColorsMenu.AddMenuItem("1", "Yellow", () =>
{
    Console.WriteLine("Color set to Yellow!");
    Console.ReadLine();
    return "";
});
moreColorsMenu.AddMenuItem("2", "Cyan", () =>
{
    Console.WriteLine("Color set to Cyan!");
    Console.ReadLine();
    return "";
});
moreColorsMenu.AddMenuItem("3", "Magenta", () =>
{
    Console.WriteLine("Color set to Magenta!");
    Console.ReadLine();
    return "";
});

// ---------------------------
// Level 2 – Primary Colors Menu
// ---------------------------
var primaryColorsMenu = new Menu("Primary Colors", EMenuLevel.Deep);
primaryColorsMenu.AddMenuItem("1", "Red", () =>
{
    Console.WriteLine("Color set to Red!");
    Console.ReadLine();
    return "";
});
primaryColorsMenu.AddMenuItem("2", "Green", () =>
{
    Console.WriteLine("Color set to Green!");
    Console.ReadLine();
    return "";
});
primaryColorsMenu.AddMenuItem("3", "Blue", () =>
{
    Console.WriteLine("Color set to Blue!");
    Console.ReadLine();
    return "";
});

primaryColorsMenu.AddMenuItem("4", "More Colors", moreColorsMenu.Run);

// ---------------------------
// Level 1 – Settings Menu
// ---------------------------
var settingsMenu = new Menu("Settings Menu", EMenuLevel.First);

settingsMenu.AddMenuItem("1", "Change Volume", () =>
{
    Console.WriteLine("Volume changed!");
    Console.ReadLine();
    return "";
});

settingsMenu.AddMenuItem("2", "Change Color", primaryColorsMenu.Run);

// ---------------------------
// Level 0 – Root Menu
// ---------------------------
var rootMenu = new Menu("Connect 4 Main Menu", EMenuLevel.Root);

rootMenu.AddMenuItem("1", "Play Game!", () =>
{
    Console.WriteLine("Starting...");
    Console.ReadLine();
    return MenuConstants.ExitKey; // exits the menu
});

rootMenu.AddMenuItem("2", "Settings", settingsMenu.Run);

rootMenu.Run();
Console.WriteLine("Finished");