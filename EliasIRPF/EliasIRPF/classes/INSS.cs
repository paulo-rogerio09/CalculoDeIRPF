using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace EliasIRPF.classes
{
    public class INSS
    {
        public double CalcularINSS(double salarioBruto/*, int dependentes*/)
        {
            double parcelainss = 0;

            if (salarioBruto <= 1518)
            {
                parcelainss +=  (salarioBruto* 0.075);
            }
            else
            {
                   parcelainss += (1518 * 0.075);
            }

            if(salarioBruto <= 2793.88)
            {
                parcelainss += (salarioBruto - 1518.01) * 0.09;
            }
            else 
            {
                parcelainss += (2793.88 - 1518.01) * 0.09;

            }

            if (salarioBruto <= 4190.83)
            {
                parcelainss += (salarioBruto - 2793.88) * 0.12;
            }
            else
            {
                parcelainss += (4190.83-2793.88 ) * 0.12;

            }

            if (salarioBruto <= 8157.41)
            {
                parcelainss += (salarioBruto - 4190.84) * 0.14;
            }


            /*double valorDependentes = dependentes * 189.59;
            double salarioinss = parcelainss + (189.59 * dependentes);*/




            return parcelainss;
        }


    }
}
