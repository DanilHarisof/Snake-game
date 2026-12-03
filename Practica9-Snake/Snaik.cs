using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практика_9__змейка_
{
    internal class Snaik
    {
        static public int Length { get; set; } = 0;
        static public int Field_size { get; set; }
        static public string Direction { get; set; }

        static public List<Cords> Body { get; set; } = new List<Cords> ();  
    }
}
