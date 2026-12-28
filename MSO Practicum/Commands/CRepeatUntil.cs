using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSO_Practicum
{
    public class CRepeatUntil : Command
    {
        private Condition condition;
        public List<Command> commands { get; private set; }
        private int times = 0;

        public CRepeatUntil(Condition condition)
        {
            this.condition = condition;
            this.commands = new List<Command>();
        }

        public void AddCommand(Command command)
        {
            commands.Add(command);
        }

        public int GetDepth()
        {
            int maxDepth = 0;
            foreach (Command command in commands)
            {
                if (command is CRepeatUntil cRepeatUntil)
                {
                    int depth = cRepeatUntil.GetDepth();
                    if (depth > maxDepth)
                        maxDepth = depth;
                }
                if (command is CRepeat cRepeat)
                {
                    int depth = cRepeat.GetDepth();
                    if (depth > maxDepth)
                        maxDepth = depth;
                }
            }
            return maxDepth + 1;
        }
        
        public void Run(Character character)
        {
            while (!condition.Check(character))
            {
                times++;
                foreach (Command command in commands)
                {
                    command.Run(character);
                }
            }
        }

        public int GetCount()
        {
            int count = 1;
            foreach (Command c in commands)
            {
                count += c.GetCount();
            }
            return count;
        }

        public override string ToString()
        {
            string body = string.Join(", ", commands);
            return string.Join(", ", Enumerable.Repeat(body, times)) + ".";
        }

        public int CountRepeats()
        {
            int count = 1;  
            foreach (Command c in commands)
            {
                if (c is CRepeatUntil inner)
                    count += inner.CountRepeats();
                if (c is CRepeat innerRepeat)
                    count += innerRepeat.CountRepeats();
            }
            return count;
        }
    }
}