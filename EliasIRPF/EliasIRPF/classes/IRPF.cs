using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EliasIRPF.classes
{
    public class IRPF
    {
        public double CalcularIRPF(double salarioINSS)
        {
            double valorIRPF = 0;
            double deducao = 0;

            if (salarioINSS <= 2428.80)
            {
                Console.WriteLine("você esta insento");
            }
           

            if (salarioINSS <= 2826.65)
            {
               valorIRPF = salarioINSS * 0.075;
                deducao = valorIRPF - 182.16;

            }
            

            if (salarioINSS <= 3751.05)
            {
                valorIRPF = salarioINSS * 0.15;
                deducao = valorIRPF - 394.16;
            }
            

            if (salarioINSS <= 4664.68)
            {
                valorIRPF = salarioINSS * 0.225;
                deducao = valorIRPF - 675.49;
            }

            if (salarioINSS > 4664.68)
            {
                valorIRPF = salarioINSS * 0.275;
                deducao = valorIRPF - 908.73;
            }

            return deducao;

        }
    }
}
