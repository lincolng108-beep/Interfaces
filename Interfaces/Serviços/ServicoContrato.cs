using Interfaces.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Serviços
{
    class ServicoContrato
    {
        public IServicoPagamento ServicoPagamento { get; set; }

        public ServicoContrato(IServicoPagamento servicoPagamento)
        {
            ServicoPagamento = servicoPagamento;
        }
        public void GerarContrato(Contrato contrato, int meses)
        {
            for (int i = 1; i <= meses; i++)
            {
               DateTime vencimento = contrato.Data.AddMonths(i);
               double valor = ServicoPagamento.Juros(contrato.ValorTotal / meses, i);
               valor = ServicoPagamento.TaxaPagamento(valor);
                
                Parcela parcela = new Parcela(vencimento, valor);
                contrato.Parcelas.Add(parcela);
            }
        }
    }
}
