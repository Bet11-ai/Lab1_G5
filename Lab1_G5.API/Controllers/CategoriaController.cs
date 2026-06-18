using Lab1_G5.Dominio.EntidadesTipadas;
using Lab1_G5.Dominio.InterfazLN;
using Microsoft.AspNetCore.Mvc;

namespace Lab1_G5.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaLN _categoriaLN;

        public CategoriaController(ICategoriaLN categoriaLN)
        {
            _categoriaLN = categoriaLN;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            var resultado = _categoriaLN.Listar();
            return Ok(resultado);
        }

        [HttpPost]
        public IActionResult Insertar([FromBody] TCategorium categoria)
        {
            var resultado = _categoriaLN.Insertar(categoria);
            return Ok(resultado);
        }
    }
}