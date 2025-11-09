using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15
{
    internal class Mag:IntAt,IntHP
    {
        public void Atack()
        {
            Console.WriteLine("Маг атакует.");
        }
        public void HP()
        {
            Console.WriteLine("Маг лечит союзников.");
        }
    }
}
