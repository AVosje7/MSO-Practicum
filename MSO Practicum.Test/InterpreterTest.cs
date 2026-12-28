using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Drawing;
using Xunit;

namespace MSO_Practicum.Test
{
    public class InterpreterTest : IDisposable
    {
        private readonly List<string> tempFiles = new List<string>();

        private Interpreter Load(string content)
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            File.WriteAllText(path, content);
            tempFiles.Add(path);

            var interpreter = new Interpreter();
            interpreter.LoadFile(path);
            return interpreter;
        }

        private static Character RunAll(Interpreter interpreter)
        {
            var character = new Character(new Grid(), Direction.East, new Point(0, 0));
            foreach (Command command in interpreter.commands)
                command.Run(character);
            return character;
        }

        public void Dispose()
        {
            foreach (string path in tempFiles)
                if (File.Exists(path)) File.Delete(path);
        }

        [Fact]
        public void LoadFile_Repeat_RunsIndentedBodyTheGivenNumberOfTimes()
        {
            var c = RunAll(Load("Repeat 3\n    Move 1"));
            Assert.Equal(new Point(3, 0), c.position);
        }

        [Fact]
        public void LoadFile_CommandAfterRepeatBody_IsNotPartOfTheRepeat()
        {
            var c = RunAll(Load("Repeat 2\n    Move 1\nMove 5"));
            Assert.Equal(new Point(7, 0), c.position);   // 2 + 5
        }

        [Fact]
        public void LoadFile_NestedRepeat_MultipliesTheCounts()
        {
            var c = RunAll(Load("Repeat 2\n    Repeat 3\n        Move 1"));
            Assert.Equal(new Point(6, 0), c.position);
        }

        [Fact]
        public void GetMetrics_SingleRepeat()
        {
            var interpreter = Load("Repeat 2\n    Move 1");
            var metrics = interpreter.GetMetrics(interpreter.commands);
            Assert.Equal(new List<int> { 2, 1, 1 }, metrics);
        }

        [Fact]
        public void GetMetrics_NestedRepeat_CountsBothRepeatsAndDepthTwo()
        {
            var interpreter = Load("Repeat 2\n    Repeat 3\n        Move 1");
            var metrics = interpreter.GetMetrics(interpreter.commands);
            Assert.Equal(new List<int> { 3, 2, 2 }, metrics);
        }

        [Fact]
        public void GetMetrics_ParsedNestedRepeatUntil_CountsDepthAndRepeats()
        {
            var interpreter = new Interpreter();
            var commands = interpreter.InterpretLines(new List<string>
            {
                "Repeat 2",
                "    RepeatUntil WallAhead",
                "        Move 1"
            });

            Assert.Equal(new List<int> { 3, 2, 2 },
                interpreter.GetMetrics(commands));
        }

        [Theory]
        [InlineData("Move")]
        [InlineData("Move abc")]
        [InlineData("Turn sideways")]
        [InlineData("Repeat -1")]
        [InlineData("RepeatUntil WallAhed")]
        [InlineData("Mvoe 1")]
        public void InterpretLines_InvalidSyntax_ThrowsFormatException(string line)
        {
            var interpreter = new Interpreter();

            var exception = Assert.Throws<FormatException>(() =>
                interpreter.InterpretLines(new List<string> { line }));

            Assert.Contains("line 1", exception.Message);
        }
    }
}