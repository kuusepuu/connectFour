using BLL;

namespace MenuSystem
{
    public class PlayerColorMenu
    {
        public event Action? OnValueChanged; // notify parent menu when a player color/type changes

        private readonly Menu _menu;
        private readonly GameConfiguration _config;

        private PlayerColorMenu(GameConfiguration config, Func<int, EPlayerColors> chooseColor)
        {
            _config = config;
            _menu = new Menu("Configure Player Colors & Types", EMenuLevel.Deep);

            // --- Player 1 ---
            _menu.AddMenuItem("", () =>
            {
                _config.Player1Color = chooseColor(1);
                OnValueChanged?.Invoke();
                RefreshMenu();
                return "";
            });

            _menu.AddMenuItem("", () => 
                ShowPlayerTypeMenu(t => _config.P1Type = t)
            );

            // --- Player 2 ---
            _menu.AddMenuItem("", () =>
            {
                _config.Player2Color = chooseColor(2);
                OnValueChanged?.Invoke();
                RefreshMenu();
                return "";
            });
            
            _menu.AddMenuItem("", () => 
                ShowPlayerTypeMenu(t => _config.P2Type = t)
            );
            
            RefreshMenu();
        }

        public static PlayerColorMenu Create(GameConfiguration config, Func<int, EPlayerColors> chooseColor)
            => new PlayerColorMenu(config, chooseColor);

        public string Run() => _menu.Run();

        public void RefreshMenu()
        {
            _menu.UpdateMenuItem(0, $"Player 1: {_config.Player1Color}");
            _menu.UpdateMenuItem(1, $"Player 1: {_config.P1Type}");
            _menu.UpdateMenuItem(2, $"Player 2: {_config.Player2Color}");
            _menu.UpdateMenuItem(3, $"Player 2: {_config.P2Type}");
            
        }
        
        private string ShowPlayerTypeMenu(Action<EPlayerType> setPlayerType)
        {
            var list = Enum.GetNames(typeof(EPlayerType)).ToList();
            var typeMenu = new Menu("Type Menu", EMenuLevel.Deep);

            foreach (var type in list)
            {
                typeMenu.AddMenuItem(type, () =>
                {
                    var parsed = (EPlayerType)Enum.Parse(typeof(EPlayerType), type);
                    setPlayerType(parsed);
                    OnValueChanged?.Invoke();
                    RefreshMenu();
                    return "BACK";
                });
            }

            return typeMenu.Run();
        }
    }
}