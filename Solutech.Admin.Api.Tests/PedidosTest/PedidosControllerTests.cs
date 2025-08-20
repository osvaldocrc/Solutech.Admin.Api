using Microsoft.AspNetCore.Mvc;
using Solutech.Admin.Api.Controllers;
using Solutech.Admin.Api.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace Solutech.Admin.Api.Tests.PedidosTest
{
    public class PedidosControllerTests
    {
        private readonly SolutechContext _context;

        public PedidosControllerTests()
        {
            _context = TestHelper.GetInMemoryContext();
        }


        /// <summary>
        /// Prueba unitaria que verifica que el método <see cref="PedidosController.GetPedido(int)"/>
        /// retorna un pedido existente correctamente.
        /// </summary>
        /// <returns>Tarea asincrónica que representa la ejecución de la prueba.</returns>
        [Fact]
        public async Task GetPedido_ReturnsPedido_WhenPedidoExists()
        {
            var controller = new PedidosController(_context);

            var result = await controller.GetPedido(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var pedido = Assert.IsType<Pedido>(okResult.Value);
            Assert.Equal(1, pedido.IdPedido);
            Assert.NotEmpty(pedido.DetallePedidos);
        }


        /// <summary>
        /// Prueba unitaria que verifica que el método <see cref="PedidosController.GetPedido(int)"/>
        /// retorna un NotFound cuando el pedido con el Id especificado no existe.
        /// </summary>
        /// <returns>Tarea asincrónica que representa la ejecución de la prueba.</returns>
        [Fact]
        public async Task GetPedido_ReturnsNotFound_WhenPedidoDoesNotExist()
        {
            var controller = new PedidosController(_context);

            var result = await controller.GetPedido(999);

            Assert.IsType<NotFoundResult>(result.Result);
        }


        /// <summary>
        /// Prueba unitaria que verifica que el método <see cref="PedidosController.ListarPedidos"/>
        /// retorna todos los pedidos existentes en el contexto.
        /// </summary>
        /// <returns>Tarea asincrónica que representa la ejecución de la prueba.</returns>
        [Fact]
        public async Task ListarPedidos_ReturnsAllPedidos()
        {
            var controller = new PedidosController(_context);

            var result = await controller.ListarPedidos();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var pedidos = Assert.IsAssignableFrom<IEnumerable<Pedido>>(okResult.Value);
            Assert.Equal(2, pedidos.Count());
        }


        /// <summary>
        /// Prueba unitaria que verifica que el método <see cref="PedidosController.AgregarPedido"/>
        /// crea correctamente un nuevo pedido con sus detalles y lo retorna con el resultado adecuado.
        /// </summary>
        /// <returns>Tarea asincrónica que representa la ejecución de la prueba.</returns>
        [Fact]
        public async Task AgregarPedido_CreatesNewPedido()
        {
            var controller = new PedidosController(_context);
            var nuevoPedido = new Pedido
            {
                Cliente = "Nuevo Cliente",
                Estado = "Pendiente",
                Fecha = DateTime.Now,
                DetallePedidos = new List<DetallePedido>
            {
                new DetallePedido { IdProducto = 3, Cantidad = 5, PrecioUnitario = 200 }
            }
            };

            var result = await controller.AgregarPedido(nuevoPedido);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var pedido = Assert.IsType<Pedido>(createdResult.Value);
            Assert.Equal("Nuevo Cliente", pedido.Cliente);
            Assert.Single(pedido.DetallePedidos);
        }



        /// <summary>
        /// Prueba unitaria que verifica que el método <see cref="PedidosController.ActualizarPedido"/>
        /// actualiza correctamente un pedido existente en la base de datos.
        /// </summary>
        /// <returns>Tarea asincrónica que representa la ejecución de la prueba.</returns>
        [Fact]
        public async Task ActualizarPedido_UpdatesExistingPedido()
        {
            var controller = new PedidosController(_context);

            var pedidoExistente = _context.Pedidos.First();
            pedidoExistente.Cliente = "Cliente Modificado";
            pedidoExistente.Estado = "Pagado";

            var result = await controller.ActualizarPedido(pedidoExistente.IdPedido, pedidoExistente);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var pedido = Assert.IsType<Pedido>(okResult.Value);
            Assert.Equal("Cliente Modificado", pedido.Cliente);
            Assert.Equal("Pagado", pedido.Estado);
        }


        /// <summary>
        /// Prueba unitaria que verifica que el método <see cref="PedidosController.EliminarPedido"/>
        /// elimina correctamente un pedido y sus detalles asociados.
        /// </summary>
        /// <returns>Tarea asincrónica que representa la ejecución de la prueba.</returns>
        [Fact]
        public async Task EliminarPedido_DeletesPedidoAndDetails()
        {
            var controller = new PedidosController(_context);

            var result = await controller.EliminarPedido(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var mensaje = okResult.Value.GetType().GetProperty("mensaje").GetValue(okResult.Value, null);
            Assert.Equal("Pedido y sus detalles eliminados correctamente", mensaje);

            // Verificar que ya no existe
            Assert.False(_context.Pedidos.Any(p => p.IdPedido == 1));
            Assert.False(_context.DetallePedidos.Any(d => d.IdPedido == 1));
        }



        /// <summary>
        /// Prueba unitaria que verifica que el método <see cref="PedidosController.ConsultasAvanzadas"/>
        /// devuelve resultados filtrados, ordenados y paginados correctamente.
        /// </summary>
        /// <returns>Tarea asincrónica que representa la ejecución de la prueba.</returns>
        [Fact]
        public async Task ConsultasAvanzadas_ReturnsFilteredPaginatedResults()
        {
            var controller = new PedidosController(_context);

            var result = await controller.ConsultasAvanzadas(cliente: "Pinto Paredes", pagina: 1, pageSize: 1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);

            // Convertir a JsonElement
            var json = JsonSerializer.Serialize(okResult.Value);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            Assert.Equal(1, root.GetProperty("pagina").GetInt32());
            Assert.Equal(1, root.GetProperty("pageSize").GetInt32());

            var pedidos = root.GetProperty("pedidos").EnumerateArray().ToList();
            Assert.Single(pedidos);
        }
    }
}
