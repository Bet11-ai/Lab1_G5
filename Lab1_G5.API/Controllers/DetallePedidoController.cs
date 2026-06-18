using Lab1_G5.Dominio.EntidadesTipadas;
using Lab1_G5.Dominio.InterfazLN;
using Microsoft.AspNetCore.Mvc;

namespace Lab1_G5.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetallePedidoController : ControllerBase
    {
        private readonly IDetallePedidoLN _detallePedidoLN;

        public DetallePedidoController(IDetallePedidoLN detallePedidoLN)
        {
            _detallePedidoLN = detallePedidoLN;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            var resultado = _detallePedidoLN.Listar();
            return Ok(resultado);
        }

        [HttpPost]
        public IActionResult Insertar([FromBody] TDetallesPedido detalle)
        {
            var resultado = _detallePedidoLN.Insertar(detalle);
            return Ok(resultado);
        }
    }
}