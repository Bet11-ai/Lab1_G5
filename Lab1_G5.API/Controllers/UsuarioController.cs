using Lab1_G5.Dominio.EntidadesTipadas;
using Microsoft.AspNetCore.Mvc;

namespace Lab1_G5.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        [HttpGet]
        public IActionResult Listar()
        {
            return Ok("Endpoint Usuario funcionando");
        }

        [HttpPost]
        public IActionResult Insertar([FromBody] TSegUsuario usuario)
        {
            return Ok(usuario);
        }
    }
}