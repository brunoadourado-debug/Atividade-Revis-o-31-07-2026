using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AtividadePOO
{
    public class ContaCorrente : BaseConta
    {
        public const decimal Limite = -200;

        public ContaCorrente(string titular, decimal saldoInicio) : base(titular, saldoInicio){}

        public override void Sacar(decimal ValorSaque)
        {
            if (ValorSaque <= 0)
                throw new ArgumentException("O valor não pode ser negativo");


            if (Saldo - ValorSaque < Limite)
                throw new ArgumentException("O Limite não permite o saque");

            Saldo -= ValorSaque;
            return; 
        }
    }
}