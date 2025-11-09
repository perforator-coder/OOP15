using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            Robot testRobot = new Robot("robot", 40);

            testRobot.StartWork();
            testRobot.StartWork();
            testRobot.StartRest();
            testRobot.StartWork();
            Console.WriteLine();

            //Задание 2
            Lamp lamp = new Lamp();
            went went = new went();
            lamp.Turn();
            lamp.Turn();
            lamp.SetLite(30);
            went.Turn();
            went.Turn();
            Console.WriteLine();

            //задание 3
            Phone phone = new Phone(150, 3);
            Notebook notebook = new Notebook(15000);
            int tmp_out = phone.prise() + notebook.prise();
            phone.quara();
            Console.WriteLine($"Общяя сумма ноутбука и телефона: {tmp_out}.");
            Console.WriteLine();
            //задание  4
            War war = new War();  
            Mag mag = new Mag();
            war.Atack();
            mag.Atack();
            mag.HP();
            Console.WriteLine();
            //задание 5
            BankAC AC1 = new BankAC(0);
            BankAC AC2 = new BankAC(0);

            AC1.Add(1000);
            AC1.Info();
            AC1.Transl(AC2, 50);
            AC1.Info();
            AC2.Info();
            AC2.Transl(AC1, 5);
            AC2.Info();
            AC1.Info();
        }
    }
}
