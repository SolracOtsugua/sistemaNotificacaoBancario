using System;

namespace SistemaNotificacaoBancarioPOO
{
    class Program
    {
        static void EnviarEmail(string msg)
        {
            Console.WriteLine($"Enviando E-mail: {msg}");
        }

        static void EnviarSMS(string msg)
        {
            Console.WriteLine($"Enviando SMS: {msg}");
        }

        static void Main(string[] args)
        {
            //Instanciando o objeto conta bancária
            ContaBancaria minhaConta = new ContaBancaria("Carlos", 1500.00, 500.00);

            Console.WriteLine($"A conta para {minhaConta.Titular} Foi criada com sucesso");
            Console.WriteLine($"O saldo é: R$ {minhaConta.Saldo}");

            //Fazendo testes de saques
            minhaConta.Sacar(200, EnviarEmail);
            Console.WriteLine($"Novo saldo após o saque é: R$ {minhaConta.Saldo}");

            minhaConta.Sacar(1200, EnviarSMS);
            Console.WriteLine($"Novo saldo após o saque é: R$ {minhaConta.Saldo}");

            minhaConta.Sacar(300, EnviarEmail);
            Console.WriteLine($"Novo saldo após o saque é: R$ {minhaConta.Saldo}");

            minhaConta.Sacar(400, EnviarSMS);
            Console.WriteLine($"Novo saldo após o saque é: R$ {minhaConta.Saldo}");
        }
    }
}
