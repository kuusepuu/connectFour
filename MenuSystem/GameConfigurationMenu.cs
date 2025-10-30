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
            Func<int, string> chooseColor,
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

                var id = selectConfigId(list);
                if (id == null) return "";

                var loaded = configRepo.Load(id);
                
                // Different behavior depending on repository type
                if (configRepo is ConfigRepositoryJson)
                {
                    // JSON repo -> keep same reference (menus etc.)
                    config.CopyFrom(loaded);
                }
                else
                {
                    // EF repo -> replace object entirely
                    config = loaded;
                }
                
                config.SourceFileName = id + ".json";
                boardMenu.RefreshMenu();
                playerMenu.RefreshMenu();
                RefreshLabels(menu, config);
                return "";
            });

            // --- Delete Configuration ---
            menu.AddMenuItem("Delete Configuration", () =>
            {
                var list = configRepo.List();
                if (list.Count == 0) return "";

                var id = selectConfigId(list);
                if (id == null) return "";

                configRepo.Delete(id);
                RefreshLabels(menu, config);
                return "";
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
