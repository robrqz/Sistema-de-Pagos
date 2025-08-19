using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistema_de_pagos_Test.EntityTransaccion;
using Sistema_de_pagos_Test.Interface;

namespace Sistema_de_pagos_Test.Pago_Service
{
    public class ServicioPagos
    {
        private readonly IPasarelaDePagos _pasarela;
        private readonly IRepositorioTransacciones _repo;

        public ServicioPagos(IPasarelaDePagos pasarela, IRepositorioTransacciones repo)
        {
            _pasarela = pasarela;
            _repo = repo;
        }

        public string Pagar(decimal monto, string metodo)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto debe ser mayor a 0");

            if (string.IsNullOrWhiteSpace(metodo))
                throw new ArgumentException("Método inválido");

            var aprobado = _pasarela.ProcesarPago(monto, metodo);

            var estado = aprobado ? "Aprobado" : "Rechazado";

            _repo.GuardarTransaccion(new Transaccion
            {
                Monto = monto,
                Metodo = metodo,
                Estado = estado
            });

            return estado;
        }
    }
}
