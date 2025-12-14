using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MinimalWargame.Core; // <-- если у тебя другое пространство имён ядра, поменяй

namespace MinimalWargame.Wpf   // <-- здесь поставь namespace твоего WPF-проекта
{
    public partial class MainWindow : Window
    {
        private const string SaveFile = "savegame.json";

        private GameEngine _engine = null!;
        private readonly JsonGameStateStorage _storage = new();

        // выбранный юнит
        private Unit? _selectedUnit;

        // выбранная активная способность (null = режим перемещения)
        private int? _selectedAbilityIndex;

        public MainWindow()
        {
            InitializeComponent();

            if (File.Exists(SaveFile))
            {
                var state = _storage.Load(SaveFile);
                _engine = new GameEngine(state);
            }
            else
            {
                var state = CreateNewGame();
                _engine = new GameEngine(state);
            }

            RenderAll();
        }

        private GameState CreateNewGame()
        {
            var state = new GameState
            {
                Board = new Board(8, 8),
                CurrentFaction = Faction.Red
            };

            var red = new Unit
            {
                Name = "Red Soldier",
                Faction = Faction.Red,
                MaxHealth = 10,
                CurrentHealth = 10,
                Armor = 1,
                MoveRange = 3,
                AttackRange = 2,
                AttackDamage = 4,
                PassiveArmorBonus = 1
            };

            var blue = new Unit
            {
                Name = "Blue Soldier",
                Faction = Faction.Blue,
                MaxHealth = 10,
                CurrentHealth = 10,
                Armor = 0,
                MoveRange = 3,
                AttackRange = 2,
                AttackDamage = 4,
                PassiveArmorBonus = 0
            };

            state.Units.Add(red);
            state.Units.Add(blue);

            state.Board.PlaceUnit(red, new Position(1, 1));
            state.Board.PlaceUnit(blue, new Position(6, 6));

            // Преграды
            state.Board.GetCell(new Position(3, 3)).Terrain = TerrainType.Obstacle;
            state.Board.GetCell(new Position(3, 4)).Terrain = TerrainType.Obstacle;
            state.Board.GetCell(new Position(4, 3)).Terrain = TerrainType.Obstacle;

            state.RebuildAbilities();

            return state;
        }

        // ------------------------- РЕНДЕР -------------------------

        private void RenderAll()
        {
            RenderStatus();
            RenderBoard();
            RenderAbilities();
        }

        private void RenderStatus()
        {
            CurrentFactionText.Text = _engine.State.CurrentFaction.ToString();

            if (_selectedUnit != null)
            {
                MessageText.Text =
                    $"Выбран: {_selectedUnit.Name} HP:{_selectedUnit.CurrentHealth}/{_selectedUnit.MaxHealth}";
            }
            else
            {
                MessageText.Text = string.Empty;
            }
        }

        private void RenderBoard()
        {
            var board = _engine.State.Board;
            BoardGrid.Rows = board.Height;
            BoardGrid.Columns = board.Width;
            BoardGrid.Children.Clear();

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    var pos = new Position(x, y);
                    var cell = board.GetCell(pos);

                    var btn = new Button
                    {
                        Margin = new Thickness(1),
                        Tag = pos
                    };

                    if (cell.OccupyingUnit != null)
                    {
                        var u = cell.OccupyingUnit;
                        btn.Content = u.Faction == Faction.Red ? "R" : "B";
                        btn.ToolTip = $"{u.Name} HP:{u.CurrentHealth}/{u.MaxHealth}";
                        btn.FontWeight = FontWeights.Bold;
                        btn.Background = u.Faction == Faction.Red
                            ? Brushes.LightCoral
                            : Brushes.LightSkyBlue;
                    }
                    else if (cell.Terrain == TerrainType.Obstacle)
                    {
                        btn.Content = "#";
                        btn.Background = Brushes.Gray;
                    }
                    else
                    {
                        btn.Content = ".";
                        btn.Background = Brushes.Beige;
                    }

                    btn.Click += Cell_Click;
                    BoardGrid.Children.Add(btn);
                }
            }
        }

        private void RenderAbilities()
        {
            AbilitiesPanel.Children.Clear();

            if (_selectedUnit == null)
                return;

            // активноcти
            for (int i = 0; i < _selectedUnit.Abilities.Count; i++)
            {
                if (_selectedUnit.Abilities[i] is IActiveAbility active)
                {
                    var btn = new Button
                    {
                        Content = active.Name,
                        Margin = new Thickness(0, 0, 8, 0),
                        Tag = i
                    };
                    btn.Click += AbilityButton_Click;

                    AbilitiesPanel.Children.Add(btn);
                }
            }

            // Отдельная кнопка "Ход" (перемещение)
            var moveBtn = new Button
            {
                Content = "Ход",
                Margin = new Thickness(0, 0, 8, 0),
                Tag = -1
            };
            moveBtn.Click += AbilityButton_Click;
            AbilitiesPanel.Children.Add(moveBtn);
        }

        // ------------------------- ОБРАБОТЧИКИ КНОПОК -------------------------

        private void AbilityButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn)
                return;

            if (_selectedUnit == null)
                return;

            if (btn.Tag is int index)
            {
                if (index >= 0)
                {
                    _selectedAbilityIndex = index;
                    var ability = _selectedUnit.Abilities[index];
                    MessageText.Text = $"Выбрана способность: {ability.Name}";
                }
                else
                {
                    // -1 = режим перемещения
                    _selectedAbilityIndex = null;
                    MessageText.Text = "Режим: перемещение";
                }
            }
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not Position pos)
                return;

            var cell = _engine.State.Board.GetCell(pos);
            var unitInCell = cell.OccupyingUnit;

            try
            {
                if (_selectedUnit == null)
                {
                    // выбираем своего юнита
                    if (unitInCell != null &&
                        unitInCell.Faction == _engine.State.CurrentFaction &&
                        unitInCell.IsAlive)
                    {
                        _selectedUnit = unitInCell;
                        _selectedAbilityIndex = null;
                    }
                }
                else
                {
                    if (_selectedAbilityIndex.HasValue)
                    {
                        // выбрана способность → применяем её на выбранную клетку
                        int abilityIndex = _selectedAbilityIndex.Value;
                        var cmd = new UseAbilityCommand(_selectedUnit.Id, abilityIndex, pos);
                        _engine.ExecuteCommand(cmd);
                        _engine.EndTurn();
                        _selectedUnit = null;
                        _selectedAbilityIndex = null;
                    }
                    else
                    {
                        // режим перемещения
                        var cmd = new MoveUnitCommand(_selectedUnit.Id, pos);
                        _engine.ExecuteCommand(cmd);
                        _engine.EndTurn();
                        _selectedUnit = null;
                    }

                    // проверка конца игры
                    if (_engine.IsGameOver(out var winner))
                    {
                        string msg = winner.HasValue
                            ? $"Победитель: {winner}"
                            : "Ничья (все мертвы)";
                        MessageBox.Show(msg, "Игра окончена",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка хода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            RenderAll();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _storage.Save(_engine.State, SaveFile);
            MessageBox.Show("Игра сохранена.", "Сохранение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(SaveFile))
            {
                MessageBox.Show("Файл сохранения не найден.", "Загрузка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var state = _storage.Load(SaveFile);
            _engine = new GameEngine(state);
            _selectedUnit = null;
            _selectedAbilityIndex = null;
            RenderAll();
        }

        private void EndTurn_Click(object sender, RoutedEventArgs e)
        {
            _engine.EndTurn();
            _selectedUnit = null;
            _selectedAbilityIndex = null;
            RenderAll();
        }
    }
}
