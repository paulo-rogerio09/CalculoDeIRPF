using System;

namespace EliasIRPF.classes
{
    public class Contribuinte
    {
        public string _nome;
        public string _cpf;
        private double _salarioBruto;
        public int _numeroDependentes;
        public double _salarioLiquido;

        public void SetSalarioBruto(double valor)
        {
            if (valor < 0)
            {
                Console.WriteLine("Erro: O salário não pode ser negativo! Definindo como 0.");
                _salarioBruto = 0;
            }
            else
            {
                _salarioBruto = valor;
            }
        }
        public double GetSalarioBruto() 
        { 
            return _salarioBruto; 
        }
        public double CalcularINSS()
        {
            double valorInss = 0;

            if (_salarioBruto <= 1518.00)
            {
                valorInss = _salarioBruto * 0.075;
            }
            else
            {
                valorInss += (1518.00 * 0.075);

                if (_salarioBruto <= 2793.88)
                {
                    valorInss += (_salarioBruto - 1518.01) * 0.09;
                }
                else
                {
                    valorInss += (2793.88 - 1518.01) * 0.09;

                    if (_salarioBruto <= 4190.83)
                    {
                        valorInss += (_salarioBruto - 2793.88) * 0.12;
                    }
                    else
                    {
                        valorInss += (4190.84 - 2793.88) * 0.12;

                        double limiteQuartaFaixa = _salarioBruto;
                        if (limiteQuartaFaixa > 8157.41)
                        {
                            limiteQuartaFaixa = 8157.41;
                        }
                        valorInss += (limiteQuartaFaixa - 4190.83) * 0.14;
                    }
                }
            }
            return valorInss;
        }

        public double CalcularBaseCalculo()
        {
            double inss = CalcularINSS();
            double deducaoDependentes = _numeroDependentes * 189.59;
            double baseCalculo = _salarioBruto - inss - deducaoDependentes;
            return baseCalculo;
        }

        public double CalcularIRPF()
        {
            double baseCalc = CalcularBaseCalculo();
            double imposto = 0;

            if (baseCalc <= 2428.80)
            {
                imposto = 0; 
            }
            else if (baseCalc <= 2826.65)
            {
                imposto = (baseCalc * 0.075) - 182.16;
            }
            else if (baseCalc <= 3751.05)
            {
                imposto = (baseCalc * 0.15) - 394.16;
            }
            else if (baseCalc <= 4664.68)
            {
                imposto = (baseCalc * 0.225) - 675.49;
            }
            else
            {
                imposto = (baseCalc * 0.275) - 908.73;
            }

            return imposto;
        }

        public void AtualizarSalarioLiquido()
        {
            double inss = CalcularINSS();
            double irpf = CalcularIRPF();
            _salarioLiquido = _salarioBruto - inss - irpf;
        }
    }
}