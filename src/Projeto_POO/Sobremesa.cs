using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XulambsFoods
{
    public class Sobremesa : IItemPedido
    {
        private ESobremesa _tipo;

        public Sobremesa(ESobremesa tipo)
        {
            _tipo = tipo;
        }

        public double CalcularValorFinal()
        {
            return _tipo.Valor();
        }

        public override string ToString()
        {
            return $"Sobremesa: {_tipo.Nome()} - {CalcularValorFinal():C2}";
        }
    }
}
