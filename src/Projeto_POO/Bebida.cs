using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XulambsFoods
{
    public class Bebida : IItemPedido
    {
        private EBebida _tipo;

        public Bebida(EBebida tipo)
        {
            _tipo = tipo;
        }

        public double CalcularValorFinal()
        {
            return _tipo.Valor();
        }

        public override string ToString()
        {
            return $"Bebida: {_tipo.Nome()} - {CalcularValorFinal():C2}";
        }
    }
}
