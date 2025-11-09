using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15
{

    //интерфейс 2 задания
    internal interface Turn
    {
        void Turn();
    }
    internal interface SetLite
    {
        void SetLite(int input);
    }
    //интерфейс 3 задания
    internal interface Intprise
    {
        int prise();
    }
    internal interface Intquara
    {
        void quara();
    }
    // интерфейс 4 задания
    internal interface IntAt
    {
        void Atack();
    }
    internal interface IntHP
    {
        void HP();
    }
    //интерфейс 5 задания
    internal interface Intinput
    {
        void Add(int input);
        void Take(int input);
    }
    internal interface Inttransl 
    {
        void Transl(BankAC target,int input);
    }
}
