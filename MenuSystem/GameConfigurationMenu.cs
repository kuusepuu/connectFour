using BLL;
using DataAccessLayer;

namespace MenuSystem
{
    public class GameConfigurationMenu
    {
        public static Menu Create(
            GameConfiguration config,
            IRepository<GameConfiguration> configRepo,
            Func<string> enterName,
            Func<int, int, int, string, int> adjustValue,
            Func<int, EPlayerColors> chooseColor,
            Func<List<(string id, string description)>, string?> selectConfigId // <-- UI layer delegate
        )
        {
            var menu = new Menu("Game Configuration", EMenuLevel.First);

            // --- Info labels ---
            menu.AddMenuItem("", () => ""); // Board Configuration summary
            menu.AddMenuItem("", () => ""); // Player summary

            // --- Submenus ---
            var boardMenu = ConfigureBoardMenu.Create(config, enterName, adjustValue);
            boardMenu.OnValueChanged += () => RefreshLabels(menu, config);
            menu.AddMenuItem("Configure Game Board", boardMenu.Run);

            var playerMenu = PlayerColorMenu.Create(config, chooseColor);
            playerMenu.OnValueChanged += () => RefreshLabels(menu, config);
            menu.AddMenuItem("Configure Player Colors & Types", playerMenu.Run);

            // --- Save Configuration ---
            menu.AddMenuItem("Save Configuration", () =>
            {
                var savedId = configRepo.Save(config);
                config.SourceFileName = savedId + ".json";
                RefreshLabels(menu, config);
                return "";
            });

            // --- Save as New Configuration ---
            menu.AddMenuItem("Save Configuration as New", () =>
            {
                var newId = configRepo.SaveNew(config);
                config.SourceFileName = newId + ".json";
                RefreshLabels(menu, config);
                return "";
            });

            // --- Load Configuration ---
            menu.AddMenuItem("Load Configuration", () =>
            {
                var list = configRepo.List();
                if (list.Count == 0) return "";
                
                var loadMenu = new Menu("Load Configuration", EMenuLevel.Deep);

                foreach (var configItem in list)
                {
                    //for testing, remove id later
                    loadMenu.AddMenuItem(configItem.description + " " +configItem.id, () =>
                    {
                        var loaded = configRepo.Load(configItem.id);
                        config.CopyFrom(loaded);
                        //TODO this could become a problem, make id include json in data access layer
                        config.SourceFileName = configItem.id + ".json";

                        boardMenu.RefreshMenu();
                        playerMenu.RefreshMenu();
                        RefreshLabels(menu, config);

                        return "BACK";
                    });
                }

                return loadMenu.Run();
            });

            // --- Delete Configuration ---
            menu.AddMenuItem("Delete Configuration", () =>
            {
                var list = configRepo.List();
                if (list.Count == 0) return "";
                var deleteMenu = new Menu("Delete Configuration", EMenuLevel.Deep);

                foreach (var configItem in list)
                {
                    deleteMenu.AddMenuItem(configItem.description + " " +configItem.id, () =>
                    {
                        configRepo.Delete(configItem.id);
                        RefreshLabels(menu, config);
                        return "BACK";
                    });
                }
                return deleteMenu.Run();
            });

            RefreshLabels(menu, config);
            return menu;
        }

        private static void RefreshLabels(Menu menu, GameConfiguration config)
        {
            menu.UpdateMenuItem(0,
                $"Board: {config.BoardWidth}x{config.BoardHeight}, Win {config.WinCondition}, Cylindrical {(config.IsCylindrical ? "ON" : "OFF")}");

            menu.UpdateMenuItem(1,
                $"Players: P1 {config.Player1Color}/{config.P1Type}, P2 {config.Player2Color}/{config.P2Type}");
        }
    }
}