using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15
{
    internal class BankAC:Intinput,Inttransl
    {
        private int balans;

        public BankAC(int balans)
        {
            this.balans = balans;
        }

        public void Add(int input)
        {
            if (input <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR:Нельзя пополнить баланс на 0 или меньше.");
                Console.ResetColor();
                return;
            }
            balans += input;
            Console.WriteLine($"Баланс пополнен,{balans}");
        }
        public void Take(int input)
        {
            if (input <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR:Нельзя взять 0 или меньше.");
                Console.ResetColor();
                return;
            }
            else if (balans - input < 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR: не хватает средств на балансе.");
                Console.ResetColor();
                return;
            } 
            balans -= input;
            Console.WriteLine($"Списано {input}, баланс: {balans}");
        }
        public void Transl(BankAC target,int input)
        {
            if (input <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR:Нельзя перевести на другой счет 0 или меньше.");
                Console.ResetColor();
                return;
            }
            else if (balans - input < 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR: не хватает средств на балансе.");
                Console.ResetColor();
                return;
            }
            balans -= input;
            Console.WriteLine("Переводим на другой счет...");
            target.Add(input);
        }

        public void Info()
        {
            Console.WriteLine($"Баланс:{balans}");
        }

    }
}
