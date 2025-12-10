using BLL;
using ConsoleApp;
using ConsoleUI; // For ConsoleSelector etc.
using DataAccessLayer; // For repositories
using MenuSystem;
using Microsoft.EntityFrameworkCore;

// ---------------------------
// Create default configuration
// ---------------------------
var config = new GameConfiguration();
IRepository<GameConfiguration> configRepo;
IRepository<GameSession> sessionRepo;


//configRepo = new ConfigRepositoryJson();
//sessionRepo = new SessionRepositoryJson();

using var dbContext = GetDbContext(); 
configRepo = new ConfigRepositoryEF(dbContext);
sessionRepo = new SessionRepositoryEF(dbContext);
Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---------------------------
// Configuration Menu
// ---------------------------
var configMenu = GameConfigurationMenu.Create(
    config,
    configRepo,
    ConsoleBoardSelector.EnterName, // Input for config name
    ConsoleBoardSelector.ArrowAdjust, // Arrow-based numeric adjuster
    playerNum => ConsoleColorSelector.ChooseColor(config, playerNum), // Color chooser
    list => ConsoleSelector.SelectFromList(list, "Select Configuration") // Interactive selection
);

// ---------------------------
// Root Menu
// ---------------------------
var rootMenu = new Menu("Connect 4 Main Menu", EMenuLevel.Root);

rootMenu.AddMenuItem("Play New Game!", () =>
{
    //TODO: ask for name
    config.RecomputeHash();
    var session = new GameSession(config);
    var controller = new GameController(session, sessionRepo);
    controller.GameLoop();
    return "";
});

rootMenu.AddMenuItem("Play Saved Game", () =>
{
    var playSavedMenu = new Menu("Play Saved Games", EMenuLevel.First);

    foreach (var save in sessionRepo.List())
    {
        playSavedMenu.AddMenuItem(save.description, () =>
        {
            var loaded = sessionRepo.Load(save.id);
            var controller = new GameController(loaded, sessionRepo);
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
        deleteMenu.AddMenuItem(save.description, () =>
        {
            sessionRepo.Delete(save.id);
            return "ROOT"; // returns to Delete Saved Games menu
        });
    }

    return deleteMenu.Run();
});

rootMenu.AddMenuItem("Run AI Tests", () =>
{
    var aiTests = new AiTests();
    var summary = aiTests.RunAllTests();
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
    return "";
});

rootMenu.AddMenuItem("Configure Game", configMenu.Run); // Launch configuration system


rootMenu.Run();
Console.WriteLine("Finished");

AppDbContext GetDbContext()
{
    // ========================= DB STUFF ========================
    var homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    homeDirectory = homeDirectory + Path.DirectorySeparatorChar;

    // We are using SQLite
    var connectionString = $"Data Source={homeDirectory}app.db";

    var contextOptions = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlite(connectionString)
        .EnableDetailedErrors()
        .EnableSensitiveDataLogging()
        //.LogTo(Console.WriteLine)
        .Options;

    var dbContext = new AppDbContext(contextOptions);

    // apply any pending migrations (recreates db as needed)
    dbContext.Database.Migrate();

    return dbContext;
}