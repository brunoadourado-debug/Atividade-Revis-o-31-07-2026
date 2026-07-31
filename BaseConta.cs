using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AtividadePOO
{
    public abstract class BaseConta
    {
        public string Titular { get; set; }
        public decimal Saldo { get; set; }

         public BaseConta(string titular, decimal saldoInicio)
        {
            Titular = titular;
            Saldo = saldoInicio;
        }

        public virtual void Depositar(decimal ValorDeposito)
        {
            if (ValorDeposito <= 0)
                throw new ArgumentException("O valor não pode ser negativo ou igual a zero");

            Saldo += ValorDeposito;
        }

         public virtual void Sacar(decimal ValorSaque)
        {
            if (ValorSaque <= 0)
                throw new ArgumentException("O valor nao pode ser menor ou igual a zero");

            Saldo -= ValorSaque;
            return;
        }

    }
}