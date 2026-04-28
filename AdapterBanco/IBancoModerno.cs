using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterBanco
{
    public interface IBancoModerno
    {
        void Depositar(double monto);
        void Retirar(double monto);
    }
}
