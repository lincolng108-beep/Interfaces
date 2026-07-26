using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Serviços
{
    class ServicoPaypal : IServicoPagamento
    {
        public double TaxaPagamento(double quantidade)
        {
            double porcentagem = quantidade * 0.02;
            return quantidade += porcentagem;
        }
        public double Juros(double quantidade, int meses)
        {
            double porcentagem = quantidade * 0.01;
            return quantidade + porcentagem * meses;
        }
    }
}
