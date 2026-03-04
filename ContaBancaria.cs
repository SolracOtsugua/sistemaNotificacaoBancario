using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNotificacaoBancarioPOO
{
     class ContaBancaria
    {
        private string _titular;
        private double _saldo;
        private double _limiteExtra;

        public string Titular
        {
            get { return _titular; }
            set { _titular = value; }
        }

        public double Saldo
        {
            get { return _saldo; }
            private set { _saldo = value; }
        }

        public double LimiteExtra
        {
            get { return _limiteExtra; }
            set
            {
                if(value < 0)
                {
                    Console.WriteLine("O limite extra não pode ser um valor negativo, o limite irá permanecer zerado");
                    _limiteExtra = 0;
                }
                else
                {
                    _limiteExtra = value;
                }
            }
        }

        public ContaBancaria(string titular, double saldo, double limiteExtra)
        {
            Titular = titular;
            Saldo = saldo;
            LimiteExtra = limiteExtra;
        }

        public void Depositar(double valor)
        {
            Saldo += valor;
        }

        public void Sacar(double valor, NotificacaoAlerta alerta)
        {
            if (valor <= (Saldo + LimiteExtra))
            {
                Saldo -= valor;

                if (valor > 1000 || Saldo < 0)
                {
                    if (alerta != null)
                    {
                        alerta($"ALERTA: Saque de alto valor ou uso de limite detectado na conta de {Titular}.");
                    }
                }
            }
        }
    }
}

//me explique o motivo de usar o value na classe da conta bancária com os métodos do titular, saldo e do limiteExtra