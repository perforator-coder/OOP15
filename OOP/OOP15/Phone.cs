using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15
{
    internal class Phone:Intprise,Intquara
    {
        private int money;
        private int mouth;

        public Phone(int money,int mouth) 
        {
            this.money = money;
            this.mouth = mouth;
        }

        public int prise()
        {
            return money;
        }
        public void quara()
        {
            Console.WriteLine($"Гарантия на телефон в месяцах :{mouth}.");
        }
    }
}
