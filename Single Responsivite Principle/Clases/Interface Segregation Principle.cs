using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Responsivite_Principle.Clases
{
    public class Interface_Segregation_Principle
    {
        public interface ITrabajador
        {
            void Trabajar();
        }

        public interface IComedor
        {
            void Comer();
        }

        public class Humano : ITrabajador, IComedor
        {
            public void Trabajar() => Console.WriteLine("Humano trabajando...");
            public void Comer() => Console.WriteLine("Humano comiendo...");
        }

        public class Robot : ITrabajador
        {
            public void Trabajar() => Console.WriteLine("Robot trabajando...");
        }

    }
}
