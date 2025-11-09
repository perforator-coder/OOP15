using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15
{
    interface Work
    {
        void StartWork();

        
    }
    interface Rest
    {
        void StartRest();
    }
    internal class Robot : Work, Rest
    {
        private string name;
        private bool ER_name;
        private int bat;
        private bool ER_bat;

        public Robot(string name, int bat)
        {
            this.CetName = name;
            this.CetBat = bat;
        }


        public string CetName
        {
            set 
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: строка с назанием робота не может быть пустой.");
                    Console.ResetColor();
                    ER_name = true;
                }
                else
                {
                    ER_name = false;
                    name = value;
                }
            }
        }


        public int CetBat
        {
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Значение батареи не в диапозоне 0 - 100.");
                    Console.ResetColor();
                    ER_bat = true;
                }
                else
                {
                    ER_bat = false;
                    bat = value;
                }
            }
        }

        public void StartWork()
        {
            if (bat != 0 && !ER_bat && !ER_name)
            {
                if (bat - 20 < 0)
                {
                    bat  = 0;
                }
                else 
                {
                    bat -= 20;
                }
                Console.WriteLine($"{name} работает, заряд {bat}.");
            } 
        }
        public void StartRest()
        {
            if (!ER_name && !ER_bat)
            {
                if (bat + 50 > 100)
                {
                    bat = 100;
                }
                else
                {
                    bat += 50;
                }
                Console.WriteLine($"{name} отдыхает, заряд {bat}.");
            }
        }
    }
}
