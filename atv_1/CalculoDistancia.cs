using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_1
{
    internal class CalculoDistancia
    {
        public SomarKilometragens(double KmInicial, double KmFinal)
        {
            double distancia = KmFinal - KmInicial;
            return distancia;
        }
    }
}
