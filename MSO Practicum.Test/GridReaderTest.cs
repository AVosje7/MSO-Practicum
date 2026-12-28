using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace MSO_Practicum.Test
{
    public class GridReaderTest
    {
        [Theory]
        [InlineData("")]
        [InlineData("oo\nooo")]
        [InlineData("o?o\nooo\nooo")]
        public void GetGrid_InvalidFile_ThrowsFormatException(string contents)
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            File.WriteAllText(path, contents);

            try
            {
                var reader = new GridReader();
                reader.LoadFile(path);

                Assert.Throws<FormatException>(() => reader.GetGrid());
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void GetGrid_ValidFile_ReturnsExpectedTiles()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            File.WriteAllText(path, "o+x\nooo\n++o");

            try
            {
                var reader = new GridReader();
                reader.LoadFile(path);

                var tiles = reader.GetGrid();

                Assert.Equal(Tile.Empty, tiles[0, 0]);
                Assert.Equal(Tile.Goal, tiles[0, 2]);
                Assert.Equal(Tile.Wall, tiles[2, 0]);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}