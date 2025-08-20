using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROGRAMACION_III
{
    internal class claNomina
    {
        public double CalcularAfp(double sueldoBruto)
        {
            return sueldoBruto * 0.0287;
        }

        public double CalcularArs(double sueldoBruto)
        {
            return sueldoBruto * 0.0304; 
        }

        public double CalcularIsr(double sueldoBruto)
        {
            double sueldoAnual = sueldoBruto * 12;
            double isrAnual = 0;

            if (sueldoAnual <= 416220)
            {
                isrAnual = 0;
            }
            else if (sueldoAnual <= 624329)
            {
                isrAnual = (sueldoAnual - 416220.01) * 0.15;
            }
            else if (sueldoAnual <= 867123)
            {
                isrAnual = (sueldoAnual - 624329.01) * 0.20 + 31216;
            }
            else
            {
                isrAnual = (sueldoAnual - 867123.01) * 0.25 + 79776;
            }

            return isrAnual / 12; // Retención mensual
        }


        public double CalcularTotalDescuento(double afp, double ars, double isr)
        {
            return afp + ars + isr;
        }

        public double CalcularSueldoNeto(double sueldoBruto, double totalDescuento)
        {
            return sueldoBruto - totalDescuento;
        }
    }
}
