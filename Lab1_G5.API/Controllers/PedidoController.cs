using Lab1_G5.Dominio.EntidadesTipadas;
using Lab1_G5.Dominio.InterfazLN;
using Microsoft.AspNetCore.Mvc;

namespace Lab1_G5.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoLN _pedidoLN;

        public PedidoController(IPedidoLN pedidoLN)
        {
            _pedidoLN = pedidoLN;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            var resultado = _pedidoLN.Listar();
            return Ok(resultado);
        }

        [HttpPost]
        public IActionResult Insertar([FromBody] TPedido pedido)
        {
            var resultado = _pedidoLN.Insertar(pedido);
            return Ok(resultado);
        }
    }
}