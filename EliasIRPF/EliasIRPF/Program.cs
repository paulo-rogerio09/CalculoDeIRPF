using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using EliasIRPF.classes;


namespace EliasIRPF
{
    public class Program
    {
        static void Main(string[] args)
        {
            Contribuinte c = new Contribuinte();

            Console.WriteLine("digite seu nome:");
            c._nome = Console.ReadLine();

            Console.WriteLine("Digite seu CPF");
            c._cpf = Console.ReadLine();

            Console.WriteLine("Digite seu salario bruto: ");
            double salarioBruto = Convert.ToDouble(Console.ReadLine());
            c.SetSalarioBruto(salarioBruto);

            Console.WriteLine("Digite seu numero de dependentes: ");
            c._numeroDependentes = Convert.ToInt32(Console.ReadLine());

            c.AtualizarSalarioLiquido();

            Console.WriteLine($"Nome: {c._nome}");
            Console.WriteLine($"Desconto INSS: R$ {c.CalcularINSS().ToString("F2")}");
            Console.WriteLine($"Base de calculo: R$ {c.CalcularBaseCalculo().ToString("F2")}");
            Console.WriteLine($"Imposto de renda: R$ {c.CalcularIRPF().ToString("F2")}");
            Console.WriteLine($"Salario liquido final: R$ {c._salarioLiquido.ToString("F2")}");

            Console.ReadKey();
        }
    }
}
