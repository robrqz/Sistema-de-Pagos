using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_pagos_Test.EntityTransaccion
{
    public class Transaccion
    {
        public decimal Monto { get; set; }
        public string Metodo { get; set; }
        public string Estado { get; set; }
    }
}
