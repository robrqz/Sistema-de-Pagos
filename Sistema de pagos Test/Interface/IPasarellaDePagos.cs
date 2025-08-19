using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistema_de_pagos_Test.EntityTransaccion;

namespace Sistema_de_pagos_Test.Interface
{
    public interface IPasarelaDePagos
    {
        bool ProcesarPago(decimal monto, string metodo);
    }

    public interface IRepositorioTransacciones
    {
        void GuardarTransaccion(Transaccion transaccion);
    }
}
