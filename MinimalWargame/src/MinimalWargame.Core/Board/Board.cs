using System.Text.Json.Serialization;

namespace MinimalWargame.Core
{
    public class Board
    {
        public int Width { get; set; }
        public int Height { get; set; }

        // Это то, с чем работает игра
        [JsonIgnore]
        public Cell[,] Cells { get; set; } = null!;

        // А это свойство используется только для сериализации/десериализации
        public List<List<Cell>> SerializedCells
        {
            get => ToList();
            set => FromList(value);
        }

        public Board() { }

        public Board(int width, int height)
        {
            Width = width;
            Height = height;
            Cells = new Cell[width, height];
            InitializeCells();
        }

        private void InitializeCells()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                {
                    Cells[x, y] = new Cell
                    {
                        Position = new Position(x, y),
                        Terrain = TerrainType.Plain
                    };
                }
        }

        public bool IsInside(Position pos) =>
            pos.X >= 0 && pos.X < Width &&
            pos.Y >= 0 && pos.Y < Height;

        public Cell GetCell(Position pos)
        {
            if (!IsInside(pos))
                throw new ArgumentOutOfRangeException(nameof(pos));

            return Cells[pos.X, pos.Y];
        }

        public void PlaceUnit(Unit unit, Position pos)
        {
            if (!IsInside(pos))
                throw new ArgumentOutOfRangeException(nameof(pos));

            var cell = GetCell(pos);
            if (cell.OccupyingUnit != null)
                throw new InvalidOperationException("Cell is already occupied.");

            cell.OccupyingUnit = unit;
            unit.Position = pos;
        }

        public void MoveUnit(Unit unit, Position target)
        {
            var fromCell = GetCell(unit.Position);
            var toCell = GetCell(target);

            if (toCell.OccupyingUnit != null)
                throw new InvalidOperationException("Target cell is occupied.");

            fromCell.OccupyingUnit = null;
            toCell.OccupyingUnit = unit;
            unit.Position = target;
        }

        // ===== помощь сериализации =====

        private List<List<Cell>> ToList()
        {
            var rows = new List<List<Cell>>(Height);
            for (int y = 0; y < Height; y++)
            {
                var row = new List<Cell>(Width);
                for (int x = 0; x < Width; x++)
                {
                    row.Add(Cells[x, y]);
                }
                rows.Add(row);
            }
            return rows;
        }

        private void FromList(List<List<Cell>> data)
        {
            if (data == null || data.Count == 0)
                throw new ArgumentException("Serialized board is empty", nameof(data));

            Height = data.Count;
            Width = data[0].Count;
            Cells = new Cell[Width, Height];

            for (int y = 0; y < Height; y++)
            {
                if (data[y].Count != Width)
                    throw new InvalidOperationException("Inconsistent row length in serialized board.");

                for (int x = 0; x < Width; x++)
                {
                    var cell = data[y][x];
                    // на всякий случай корректируем позицию
                    cell.Position = new Position(x, y);
                    Cells[x, y] = cell;
                }
            }
        }
    }
}
