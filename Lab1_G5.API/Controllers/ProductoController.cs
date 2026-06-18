using Lab1_G5.Dominio.EntidadesTipadas;
using Lab1_G5.Dominio.InterfazLN;
using Microsoft.AspNetCore.Mvc;

namespace Lab1_G5.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoLN _productoLN;

        public ProductoController(IProductoLN productoLN)
        {
            _productoLN = productoLN;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            var resultado = _productoLN.Listar();
            return Ok(resultado);
        }

        [HttpPost]
        public IActionResult Insertar([FromBody] TProducto producto)
        {
            var resultado = _productoLN.Insertar(producto);
            return Ok(resultado);
        }
    }
}