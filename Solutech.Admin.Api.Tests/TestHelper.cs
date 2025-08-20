using Microsoft.EntityFrameworkCore;
using Solutech.Admin.Api.Models;
using System;
using System.Collections.Generic;

namespace Solutech.Admin.Api.Tests
{
    public static class TestHelper
    {

        /// <summary>
        /// Crea y devuelve un contexto de base de datos en memoria para pruebas unitarias.
        /// </summary>
        /// <remarks>
        /// Cada llamada genera una base de datos aislada usando un nombre único, lo que garantiza que
        /// los tests sean independientes entre sí.
        /// </remarks>
        /// <returns>Un <see cref="SolutechContext"/> con datos de prueba preconfigurados.</returns>
        public static SolutechContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<SolutechContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Base aislada para cada test
                .Options;

            var context = new SolutechContext(options);

            // Datos de prueba
            context.Pedidos.AddRange(
                new Pedido
                {
                    IdPedido = 1,
                    Cliente = "Pedro Infante",
                    Estado = "Pendiente",
                    Fecha = DateTime.Now,
                    DetallePedidos = new List<DetallePedido>
                    {
                    new DetallePedido { IdDetalle = 1, IdProducto = 1, Cantidad = 2, PrecioUnitario = 100 }
                    }
                },
                new Pedido
                {
                    IdPedido = 2,
                    Cliente = "Pinto Paredes",
                    Estado = "Pagado",
                    Fecha = DateTime.Now,
                    DetallePedidos = new List<DetallePedido>
                    {
                    new DetallePedido { IdDetalle = 2, IdProducto = 2, Cantidad = 1, PrecioUnitario = 50 }
                    }
                },
                new Pedido
                {
                    IdPedido = 3,
                    Cliente = "Osvaldo Monge",
                    Estado = "Enviado",
                    Fecha = DateTime.Now,
                    DetallePedidos = new List<DetallePedido>
                    {
                    new DetallePedido { IdDetalle = 3, IdProducto = 1, Cantidad = 2, PrecioUnitario = 250 }
                    }
                }
            );

            context.SaveChanges();
            return context;
        }
    }
}
