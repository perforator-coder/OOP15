using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15
{
    internal class went:Turn
    {
        private bool status = false;
        public void Turn()
        {
            if (status)
            {
                status = false;
                Console.WriteLine("Вентелятор выключен.");
            }
            else if (!status)
            { 
                status = true;
                Console.WriteLine("Вентелятор включен.");
            }
        }
    }
}
