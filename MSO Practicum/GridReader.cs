
namespace MSO_Practicum
{
    public class GridReader : FileReader
    {

        // Reads a grid of tiles from the file
        public Tile[,] GetGrid()
        {
            List<String> lines = GetLines();
            int size = lines.Count;

            if (size == 0)
                throw new FormatException("The grid file is empty.");

            Tile[,] tiles = new Tile[size, size];

            for (int y = 0; y < size; y++)
            {
                if (lines[y].Length != size)
                {
                    throw new FormatException(
                        $"Grid row {y + 1} has {lines[y].Length} cells; expected {size}.");
                }

                for (int x = 0; x < size; x++)
                {
                    tiles[y, x] = lines[y][x] switch
                    {
                        'o' => Tile.Empty,
                        '+' => Tile.Wall,
                        'x' => Tile.Goal,
                        _ => throw new FormatException(
                            $"Invalid grid character '{lines[y][x]}' at row {y + 1}, column {x + 1}.")
                    };
                }
            }

            return tiles;
        }
    }
}