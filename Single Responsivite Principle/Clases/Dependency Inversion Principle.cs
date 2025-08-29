using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Responsivite_Principle.Clases
{
    public class Dependency_Inversion_Principle
    {
        public interface INotificador
        {
            void Enviar(string mensaje);
        }
        public class Email : INotificador
        {
            public void Enviar(string mensaje) =>
                Console.WriteLine("Enviando Email: " + mensaje);
        }

        public class WhatsApp : INotificador
        {
            public void Enviar(string mensaje) =>
                Console.WriteLine("Enviando WhatsApp: " + mensaje);
        }
        public class Notificacion
        {
            private readonly INotificador _notificador;

            public Notificacion(INotificador notificador)
            {
                _notificador = notificador;
            }

            public void Enviar(string mensaje)
            {
                _notificador.Enviar(mensaje);
            }
        }
    }
}
