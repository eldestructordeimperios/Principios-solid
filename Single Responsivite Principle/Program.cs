
using Single_Responsivite_Principle.Clases;
using System;
using System;
using static Single_Responsivite_Principle.Clases.Dependency_Inversion_Principle;
using static Single_Responsivite_Principle.Clases.Interface_Segregation_Principle;
using static Single_Responsivite_Principle.Clases.Liskov_Substitution_Principle;
using static Single_Responsivite_Principle.Clases.Open_Closed_Principle;
using static Single_Responsivite_Principle.Clases.Single_Responsibility_Principle;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("  ____    ___    _       ___    ____  ");
        Console.WriteLine(" / ___|  / _ \\  | |     |_ _|  |  _ \\ ");
        Console.WriteLine(" \\___ \\ | | | | | |      | |   | | | |");
        Console.WriteLine("  ___) || |_| | | |___   | |   | |_| |");
        Console.WriteLine(" |____/  \\___/  |_____| |___|  |____/ ");


        // Single Responsibility Principle
        Console.WriteLine();
        Console.WriteLine("====================================================================");
        Console.WriteLine("   ============= Single Responsibility Principle ================ ");
        Reporte reporte = new Reporte();
        Impresora impresora = new Impresora();
        GuardarArchivo guardarArchivo = new GuardarArchivo();

        string contenido = reporte.Generar();
        impresora.Imprimir(contenido);
        guardarArchivo.Guardar(contenido);

        Console.WriteLine("Reporte procesado correctamente ✅");


        //Open-Closed principle
        Console.WriteLine();
        Console.WriteLine("====================================================================");
        Console.WriteLine("      ==============  Open-Closed-Principle  ===============");
        CalculadoraDescuento calc1 = new CalculadoraDescuento(new DescuentoRegular());
        Console.WriteLine("Cliente Regular: " + calc1.Calcular(100));

        CalculadoraDescuento calc2 = new CalculadoraDescuento(new DescuentoVIP());
        Console.WriteLine("Cliente VIP: " + calc2.Calcular(100));

        CalculadoraDescuento calc3 = new CalculadoraDescuento(new DescuentoEstudiante());
        Console.WriteLine("Cliente Estudiante: " + calc3.Calcular(100));


        //Liskov Substitution Principle
        Console.WriteLine();
        Console.WriteLine("====================================================================");
        Console.WriteLine("      ===========  Liskov Substitution Principle  ============   ");
        Ave ave1 = new Aguila();
        ave1.Mostrar();
        Ave ave2 = new Pinguino();
        ave2.Mostrar();


        //Interface segretation principle
        Console.WriteLine();
        Console.WriteLine("====================================================================");
        Console.WriteLine("      ===========  Interface segretation Principle  ============   ");
        ITrabajador humano = new Humano();
        humano.Trabajar();

        IComedor humanoQueCome = new Humano();
        humanoQueCome.Comer();

        ITrabajador robot = new Robot();
        robot.Trabajar();


        //Dependency Invension Principle
        Console.WriteLine();
        Console.WriteLine("====================================================================");
        Console.WriteLine("      ===========  Dependency Invension Principle  ============   ");
        Notificacion notiEmail = new Notificacion(new Email());
        notiEmail.Enviar("Hola desde Email");

        Notificacion notiWhats = new Notificacion(new WhatsApp());
        notiWhats.Enviar("Hola desde WhatsApp");
    }
}


