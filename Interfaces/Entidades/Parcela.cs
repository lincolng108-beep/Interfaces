using System;
using System.Collections.Generic;
using System.Globalization;

namespace Interfaces.Entidades
{
    class Parcela
    {
        public DateTime Vencimento { get; set; }
        public double Valor { get; set; }

        public Parcela(DateTime vencimento, double valor)
        {
            Vencimento = vencimento;
            Valor = valor;
        }

        public override string ToString()
        {
            return Vencimento.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                + " - " + Valor.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
