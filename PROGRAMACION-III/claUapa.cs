using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PROGRAMACION_III
{
    internal class claUapa
    {
        public int calcularNota(int examen, int plataforma, int TF, int AV)
        {
            return examen + plataforma + TF + AV; 
        }

        public string calcularResultado(int nota)
        {
            if (nota >= 70)
            {
                return "Aprobado";
            }
            else
            {
                return "Reprobado";
            }
        }

        public string calcularLiteral(int nota)
        {
            if (nota >= 90) 
            {
                return "A";
            }
            else if (nota >= 80)
            {
                return "B";
            }
            else if (nota >= 70)
            {
                return "C";
            }
            else if (nota >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }
    }
}
