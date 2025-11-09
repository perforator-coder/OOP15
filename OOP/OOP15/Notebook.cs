using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15
{
    internal class Notebook:Intprise
    {
        private int money;

        public Notebook(int money)
        { 
            this.money = money;
        }

        public int prise()
        {
            return money;
        }
    }
}
