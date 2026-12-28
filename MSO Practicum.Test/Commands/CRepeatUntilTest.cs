
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Drawing;
using Xunit;

namespace MSO_Practicum.Test.Commands
{
    public class CRepeatUntilTest
    {

        [Fact]
        public void Run_RepeatsUntilWallAhead()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            File.WriteAllLines(path, new[] { "oo+", "ooo", "ooo" });

            try
            {
                using var grid = new Grid();
                grid.ReadGrid(path);
                var character = grid.character;

                var repeat = new CRepeatUntil(new WallCondition());
                repeat.AddCommand(new CMove(1));

                repeat.Run(character);

                Assert.Equal(new Point(1, 0), character.position);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void Run_NestedRepeats_ExecutesInnerRepeat()
        {
            using var grid = new Grid();

            grid.character.Move(5);       // East to (5, 0)
            grid.character.Turn(true);    // Face South
            grid.character.Move(5);       // To (5, 5)
            grid.character.Turn(false);   // Face East

            var character = grid.character;
            var inner = new CRepeat(2);
            inner.AddCommand(new CMove(2));

            var outer = new CRepeatUntil(new EdgeCondition());
            outer.AddCommand(inner);
            outer.Run(character);

            Assert.Equal(new Point(9, 5), character.position);
        }

        [Fact]
        public void GetCount_CountsItselfAndEveryCommand()
        {
            var repeat = new CRepeatUntil(new EdgeCondition());
            repeat.AddCommand(new CMove(1));
            repeat.AddCommand(new CTurn(true));

            Assert.Equal(3, repeat.GetCount());
        }

        [Fact]
        public void CountRepeats_CountsItselfAndEveryNestedRepeat()
        {
            var outer = new CRepeatUntil(new EdgeCondition());
            outer.AddCommand(new CRepeat(1));
            outer.AddCommand(new CRepeatUntil(new EdgeCondition()));
            outer.AddCommand(new CMove(1));

            Assert.Equal(3, outer.CountRepeats());
        }

        private sealed class StopAfterOneIteration : Condition
        {
            private int checks;

            public bool Check(Character character) => ++checks > 1;
        }

        [Fact]
        public void ToString_ReturnsCommandsSeparatedByComma()
        {
            using var grid = new Grid();
            var character = new Character(grid, Direction.East, new Point(0, 0));
            var repeat = new CRepeatUntil(new StopAfterOneIteration());
            repeat.AddCommand(new CMove(1));
            repeat.AddCommand(new CTurn(true));

            repeat.Run(character);

            Assert.Equal("Move 1, Turn right.", repeat.ToString());
        }

        [Fact]
        public void Run_WhenConditionIsAlreadyTrue_DoesNotRunBody()
        {
            using var grid = new Grid();
            var character = grid.character; // Starts at (0, 0), which is on the edge.

            var repeat = new CRepeatUntil(new EdgeCondition());
            repeat.AddCommand(new CMove(1));

            repeat.Run(character);

            Assert.Equal(new Point(0, 0), character.position);
        }

        [Fact]
        public void GetMetrics_ParsedRepeatUntil_CountsIt()
        {
            var interpreter = new Interpreter();
            var commands = interpreter.InterpretLines(new List<string>
            {
                "RepeatUntil WallAhead",
                "    Move 1"
            });

            var metrics = interpreter.GetMetrics(commands);

            Assert.Equal(new List<int> { 2, 1, 1 }, metrics);
        }

        [Fact]
        public void InterpretLines_UnknownRepeatUntilCondition_ThrowsFormatException()
        {
            var interpreter = new Interpreter();

            var exception = Assert.Throws<FormatException>(() =>
                interpreter.InterpretLines(new List<string> { "RepeatUntil WallAhed" }));

            Assert.Contains("line 1", exception.Message);
        }
    }
}
