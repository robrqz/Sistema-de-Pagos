using Sistema_de_pagos_Test.Interface;
using Sistema_de_pagos_Test.Pago_Service;
using Moq;
using Xunit;
using Sistema_de_pagos_Test.EntityTransaccion;


namespace Sistema_de_pagos_Test
{
    public class ServicioPagosTests
    {
        private readonly Mock<IPasarelaDePagos> _pasarelaMock;
        private readonly Mock<IRepositorioTransacciones> _repoMock;
        private readonly ServicioPagos _servicio;

        public ServicioPagosTests()
        {
            _pasarelaMock = new Mock<IPasarelaDePagos>();
            _repoMock = new Mock<IRepositorioTransacciones>();
            _servicio = new ServicioPagos(_pasarelaMock.Object, _repoMock.Object);
        }

        [Theory]
        [InlineData(50, "Tarjeta")]
        [InlineData(100.5, "Efectivo")]
        [InlineData(200, "Transferencia")]
        public void Pagar_Aprobado_RetornaEstadoAprobado_Y_GuardaTransaccion(decimal monto, string metodo)
        {
            // Arrange
            _pasarelaMock
                .Setup(p => p.ProcesarPago(monto, metodo))
                .Returns(true);

            // Act
            var resultado = _servicio.Pagar(monto, metodo);

            // Assert
            Assert.Equal("Aprobado", resultado);
            _repoMock.Verify(
                r => r.GuardarTransaccion(
                    It.Is<Transaccion>(t =>
                        t.Monto == monto &&
                        t.Metodo == metodo &&
                        t.Estado == "Aprobado"
                    )
                ),
                Times.Once
            );
        }

        [Theory]
        [InlineData(75, "Tarjeta")]
        [InlineData(150, "Efectivo")]
        [InlineData(300.25, "Transferencia")]
        public void Pagar_Rechazado_RetornaEstadoRechazado_Y_GuardaTransaccion(decimal monto, string metodo)
        {
            // Arrange
            _pasarelaMock
                .Setup(p => p.ProcesarPago(monto, metodo))
                .Returns(false);

            // Act
            var resultado = _servicio.Pagar(monto, metodo);

            // Assert
            Assert.NotEqual("Aprobado", resultado);
            _repoMock.Verify(
                r => r.GuardarTransaccion(
                    It.Is<Transaccion>(t =>
                        t.Monto == monto &&
                        t.Metodo == metodo &&
                        t.Estado == "Rechazado"
                    )
                ),
                Times.Once
            );
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Pagar_MontoInvalido_LanzaArgumentException(decimal montoInvalido)
        {
            // Act & assert
            var ex = Assert.Throws<ArgumentException>(
                () => _servicio.Pagar(montoInvalido, "Tarjeta")
            );
            Assert.Equal("El monto debe ser mayor a 0", ex.Message);

            _repoMock.Verify(r => r.GuardarTransaccion(It.IsAny<Transaccion>()), Times.Never);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Pagar_MetodoInvalido_LanzaArgumentException(string metodoInvalido)
        {
            //act & assert
            var ex = Assert.Throws<ArgumentException>(
                () => _servicio.Pagar(100, metodoInvalido)
            );
            Assert.Equal("Método inválido", ex.Message);

            _repoMock.Verify(r => r.GuardarTransaccion(It.IsAny<Transaccion>()), Times.Never);
        }
    }
}
