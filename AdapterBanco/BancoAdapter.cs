using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterBanco
{
    public class BancoAdapter : IBancoModerno
    {
        private BancoLegacy legacy;

        public BancoAdapter(BancoLegacy legacy)
        {
            this.legacy = legacy;
        }

        public void Depositar(double monto)
        {
            legacy.IngresarDinero(monto);
        }

        public void Retirar(double monto)
        {
            legacy.SacarDinero(monto);
        }
    }
}
