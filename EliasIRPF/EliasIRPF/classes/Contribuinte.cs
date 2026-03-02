using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EliasIRPF.classes
{
    public class Contribuinte
    {
        public string nome { get; set; }
        public string CPF { get; set; }
        public double salarioBruto { get; set; }
        public int numeroDependentes { get; set; }  
        public double salarioLiquido { get; set; }


    }
}
