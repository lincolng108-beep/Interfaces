using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Serviços
{
    interface IServicoPagamento
    {
        double TaxaPagamento(double quantidade);
        double Juros(double quantidade, int meses);

    }
}
