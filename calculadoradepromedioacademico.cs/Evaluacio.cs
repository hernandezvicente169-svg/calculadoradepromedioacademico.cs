using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculadoradepromedioacademico.cs
{
    internal class Evaluacion
    {
        private double nota1;
        private double nota2;
        private double nota3;
        private double nota4;

        public void EstablecerNotas(double n1, double n2, double n3, double n4)
        {
            nota1 = n1;
            nota2 = n2;
            nota3 = n3;
            nota4 = n4;
        }

        public bool NotasValidas()
        {
            if (nota1 < 0 || nota1 > 100)
            {
                return false;
            }
            if (nota2 < 0 || nota2 > 100)
            {
                return false;
            }
            if (nota3 < 0 || nota3 > 100)
            {
                return false;
            }
            if (nota4 < 0 || nota4 > 100)
            {
                return false;
            }
            return true;
        }

        public double CalcularPromedio()
        {
            return (nota1 + nota2 + nota3 + nota4) / 4.0;
        }

        public string ObtenerEstado()
        {
            double promedio = CalcularPromedio();
            if (promedio >= 70.0)
            {
                return "Aprobado";
            }
            else
            {
                return "Reprobado";
            }
        }
    }
}

