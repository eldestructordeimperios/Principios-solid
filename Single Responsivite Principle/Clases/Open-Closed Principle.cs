using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Responsivite_Principle.Clases
{
    public class Open_Closed_Principle
    {
       

public interface IDescuento
    {
        double Aplicar(double precio);
    }

    public class DescuentoRegular : IDescuento
    {
        public double Aplicar(double precio) => precio * 0.95; 
    }

    public class DescuentoVIP : IDescuento
    {
        public double Aplicar(double precio) => precio * 0.90; 
    }

    public class DescuentoEstudiante : IDescuento
    {
        public double Aplicar(double precio) => precio * 0.85; 
    }

    public class CalculadoraDescuento
    {
        private readonly IDescuento _descuento;

        public CalculadoraDescuento(IDescuento descuento)
        {
            _descuento = descuento;
        }

        public double Calcular(double precio)
        {
            return _descuento.Aplicar(precio);
        }
    }
}
}
