
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Responsivite_Principle.Clases
{
    public class Single_Responsibility_Principle
    {
        public class Reporte
        {
            public string Generar() => "Contenido del reporte";
        }

        public class Impresora
        {
            public void Imprimir(string contenido) =>
                Console.WriteLine($"Imprimiendo: {contenido}");
        }

        public class GuardarArchivo
        {
            public void Guardar(string contenido) =>
                System.IO.File.WriteAllText("reporte.txt", contenido);
        }
    }
}
