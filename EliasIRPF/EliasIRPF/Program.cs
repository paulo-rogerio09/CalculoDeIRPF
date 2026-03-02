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
            INSS inss = new INSS();
            IRPF irpf = new IRPF();


            Console.WriteLine("Digite o valor do salário bruto: ");
            double salarioBruto = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite quantos dependentes voce tem ");
            int dependentes = Convert.ToInt32(Console.ReadLine());

            double valorinssDesconto = inss.CalcularINSS(salarioBruto);
            double valorDependentes = dependentes * 189.59;
            double valorinss = salarioBruto - (valorinssDesconto + valorDependentes);
            double valoriepf = irpf.CalcularIRPF(valorinss);
            double salarioLiquido = salarioBruto - valorinssDesconto - valoriepf;
            Console.WriteLine($"esse é o valor do seu inss: {valorinssDesconto.ToString("F2")}");
            Console.WriteLine($"esse é o valor do seu irpf: {valoriepf.ToString("F2")}");
            Console.WriteLine($"esse é o valor dos seus dependentes: {valorDependentes.ToString("F2")}");
            Console.WriteLine($"voce tem um salario liquido de {salarioBruto.ToString("F2")} - {valorinssDesconto.ToString("F2")} - {valoriepf.ToString("F2")} = R${salarioLiquido.ToString("F2")}");

        }
    }
}
