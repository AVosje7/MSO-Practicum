
namespace MSO_Practicum
{
    public class Interpreter
    {
        private FileReader fileReader;
        public List<String> lines { get; private set; }
        public List<Command> commands { get; private set; }

        public Interpreter()
        {
            fileReader = new FileReader();
            lines = new List<String>();
            commands = new List<Command>();
        }

        // Loads a file from a filepath
        public void LoadFile(String filePath)
        {
            fileReader.LoadFile(filePath);
            lines = fileReader.GetLines();
            commands = InterpretLines(lines);
        }

        // Gets the metrics of the loaded commands
        public List<int> GetMetrics(List<Command> inputCommands)
        {
            List<int> metrics = new List<int>();

            int lineAmount = 0;
            int maxDepth = 0;
            int totalRepeats = 0;

            foreach (Command command in inputCommands)
            {
                lineAmount += command.GetCount();
                if (command is CRepeat cRepeat)
                {
                    totalRepeats += cRepeat.CountRepeats();
                    int depth = cRepeat.GetDepth();
                    if (depth > maxDepth)
                        maxDepth = depth;
                }
                if (command is CRepeatUntil cRepeatUntil)
                {
                    totalRepeats += cRepeatUntil.CountRepeats();
                    int depth = cRepeatUntil.GetDepth();
                    if (depth > maxDepth)
                        maxDepth = depth;
                }
            }

            metrics.Add(lineAmount);
            metrics.Add(maxDepth);
            metrics.Add(totalRepeats);

            return metrics;
        }

        // Transforms the strings into commands for the character
        public List<Command> InterpretLines(List<String> lines)
        {
            List<Command> commands = new List<Command>();
            for (int i = 0; i < lines.Count;)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    i++;
                    continue;
                }
                Command command = InterpretLine(lines[i], lines, i);
                if (command != null)
                {
                    commands.Add(command);
                    i += command.GetCount();
                }
            }
            return commands;
        }

        // Transforms a single string into the fitting command
        private Command InterpretLine(String line, List<String> lines, int currentIndex)
        {
            int indentationLevel = IndentationLevel(line);
            String[] parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            String commandName = parts[0];
            switch (commandName)
            {
                case "Move":
                    if (parts.Length != 2 || !int.TryParse(parts[1], out int amount) || amount < 0)
                    {
                        throw new FormatException(
                            $"Expected 'Move <nonnegative number>' on line {currentIndex + 1}.");
                    }
                    return new CMove(amount);
                case "Turn":
                    if (parts.Length != 2 ||
                        (parts[1] != "right" && parts[1] != "left"))
                    {
                        throw new FormatException(
                            $"Expected 'Turn right' or 'Turn left' on line {currentIndex + 1}.");
                    }

                    bool clockwise = parts[1] == "right";
                    return new CTurn(clockwise);
                case "Repeat":
                    if (parts.Length != 2 ||
                        !int.TryParse(parts[1], out int times) ||
                        times < 0)
                    {
                        throw new FormatException(
                            $"Expected 'Repeat <nonnegative number>' on line {currentIndex + 1}.");
                    }
                    
                    CRepeat cRepeat = new CRepeat(times);
                    currentIndex++;
                    while (currentIndex < lines.Count && IndentationLevel(lines[currentIndex]) > indentationLevel)
                    {
                        Command innerCommand = InterpretLine(lines[currentIndex], lines, currentIndex);
                        cRepeat.AddCommand(innerCommand);
                        currentIndex += innerCommand.GetCount();
                    }
                    return cRepeat;
                case "RepeatUntil":
                    if (parts.Length != 2)
                    {
                        throw new FormatException(
                            $"Expected 'RepeatUntil WallAhead' or 'RepeatUntil GridEdge' on line {currentIndex + 1}.");
                    }

                    Condition condition;
                    switch (parts[1])
                    {
                        case "WallAhead":
                            condition = new WallCondition();
                            break;
                        case "GridEdge":
                            condition = new EdgeCondition();
                            break;
                        default:
                            throw new FormatException(
                                $"Unknown RepeatUntil condition '{parts[1]}' on line {currentIndex + 1}.");
                    }

                    CRepeatUntil cRepeatUntil = new CRepeatUntil(condition);
                    currentIndex++;
                    while (currentIndex < lines.Count && IndentationLevel(lines[currentIndex]) > indentationLevel)
                    {
                        Command innerCommand = InterpretLine(lines[currentIndex], lines, currentIndex);
                        if (innerCommand != null)
                        {
                            cRepeatUntil.AddCommand(innerCommand);
                            currentIndex += innerCommand.GetCount();
                        }
                    }
                    return cRepeatUntil;
                default:
                    throw new FormatException(
                        $"Unknown command '{commandName}' on line {currentIndex + 1}."
                    );
            }
        }

        // Counts the leading spaces
        private int CountLeadingSpaces(string line)
        {
            int count = 0;
            foreach (char c in line)
            {
                if (c == ' ')
                    count++;
                else
                    break;
            }
            return count;
        }

        // Counts the indentation level
        private int IndentationLevel(string line)
        {
            int leadingSpaces = CountLeadingSpaces(line);
            return leadingSpaces / 4; // Assuming 4 spaces per indentation level
        }


    }
}