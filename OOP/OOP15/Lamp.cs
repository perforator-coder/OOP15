using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15
{

    internal class Lamp:Turn,SetLite
    {
        private int lait = 0;
        private bool status = false;


        public void Turn()
        {
            if (status)
            {
                lait = 0;
                status = false;
                Console.WriteLine($"Лампа выключена, уровень света {lait}.");
            }
            else if (!status)
            {
                lait = 100;
                status = true;
                Console.WriteLine($"Лампа включена, уровень света {lait}.");
            }
        }

        public void SetLite(int input)
        {
            if (input < 0 || input > 100)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: значение света не в диапозоне 0-100.");
                Console.ResetColor();
                return;
            }
            if (input == 0)
            {
                status = false;
                lait = 0;
                Console.WriteLine($"Лампа выключена, уровень света {lait}.");
            }
            else
            { 
                status = true;
                lait = input;
                Console.WriteLine($"Лампа включена, уровень света {lait}.");
            }
        }
    }
}
