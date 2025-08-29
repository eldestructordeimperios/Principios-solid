using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Responsivite_Principle.Clases
{
    public class Liskov_Substitution_Principle
    {
       

public abstract class Ave
    {
        public abstract void Mostrar();
    }

   
    public class Aguila : Ave
    {
        public override void Mostrar()
        {
            Console.WriteLine("Soy un águila y vuelo alto 🦅");
        }
    }

    public class Pinguino : Ave
    {
        public override void Mostrar()
        {
            Console.WriteLine("Soy un pingüino y nado en el agua 🐧");
        }
    }
    }
}



