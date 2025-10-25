using BLL;

namespace MenuSystem
{
    public class ConfigureBoardMenu
    {
        public event Action? OnValueChanged; // notify parent menu when config changes

        private readonly Menu _menu;
        private readonly GameConfiguration _config;

        private ConfigureBoardMenu(GameConfiguration config, Func<string> enterName, Func<int, int, int, string, int> adjustValue)
        {
            _config = config;
            _menu = new Menu("Configure Board", EMenuLevel.Deep);

            // --- Change Config Name ---
            _menu.AddMenuItem("", () =>
            {
                var newName = enterName();
                if (!string.IsNullOrEmpty(newName))
                    _config.Name = newName;

                RefreshMenu();
                OnValueChanged?.Invoke();
                return "";
            });

            // --- Board Width ---
            _menu.AddMenuItem("", () =>
            {
                _config.BoardWidth = adjustValue(_config.BoardWidth, 4, 70, "Board Width");
                AdjustWinCondition();
                RefreshMenu();
                OnValueChanged?.Invoke();
                return "";
            });

            // --- Board Height ---
            _menu.AddMenuItem("", () =>
            {
                _config.BoardHeight = adjustValue(_config.BoardHeight, 4, 70, "Board Height");
                AdjustWinCondition();
                RefreshMenu();
                OnValueChanged?.Invoke();
                return "";
            });

            // --- Win Condition ---
            _menu.AddMenuItem("", () =>
            {
                int maxWin = Math.Min(_config.BoardWidth, _config.BoardHeight);
                _config.WinCondition = adjustValue(_config.WinCondition, 3, maxWin, "Win Condition");
                RefreshMenu();
                OnValueChanged?.Invoke();
                return "";
            });

            // --- Cylindrical toggle ---
            _menu.AddMenuItem("", () =>
            {
                _config.IsCylindrical = !_config.IsCylindrical;
                RefreshMenu();
                OnValueChanged?.Invoke();
                return "";
            });

            RefreshMenu();
        }

        public static ConfigureBoardMenu Create(GameConfiguration config, Func<string> enterName, Func<int, int, int, string, int> adjustValue)
            => new ConfigureBoardMenu(config, enterName, adjustValue);

        public string Run() => _menu.Run();

        public void RefreshMenu()
        {
            _menu.UpdateMenuItem(0, $"Change Configuration Name (current: {_config.Name})");
            _menu.UpdateMenuItem(1, $"Set Board Width (current: {_config.BoardWidth})");
            _menu.UpdateMenuItem(2, $"Set Board Height (current: {_config.BoardHeight})");
            var maxWin = Math.Min(_config.BoardWidth, _config.BoardHeight);
            _menu.UpdateMenuItem(3, $"Set Win Condition (current: {_config.WinCondition}, range: 3-{maxWin})");
            _menu.UpdateMenuItem(4, $"Cylindrical Board: {(_config.IsCylindrical ? "ON" : "OFF")}");
        }

        private void AdjustWinCondition()
        {
            int maxWin = Math.Min(_config.BoardWidth, _config.BoardHeight);
            if (_config.WinCondition > maxWin)
                _config.WinCondition = maxWin;
        }
    }
}
