using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AtividadePOO
{
    public class Contapoupanca : BaseConta
    {

        public Contapoupanca(string titular, decimal saldoInicio) : base(titular, saldoInicio){}
        

        public override void Sacar(decimal ValorSaque)
        {
            if(ValorSaque > Saldo)
            throw new ArgumentException("Saldo insuficiente");


            if (ValorSaque <= 0)
                throw new ArgumentException("O valor nao pode ser menor ou igual a zero");

            Saldo -= ValorSaque;
            return;
        }
    }
}