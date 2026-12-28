using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace MSO_Practicum.Test
{
    public class FacadeTest
    {
        [Fact]
        public void Run_ResetsCharacterBeforeEachRun()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            File.WriteAllText(path, "ooo\nooo\nooo");

            try
            {
                using var facade = new Facade();
                facade.LoadCustomGrid(path);

                Assert.Equal("Move 2", facade.Run("Move 2"));
                Assert.Equal("Move 2", facade.Run("Move 2"));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}