using Lab1_G5.Dominio.EntidadesTipadas;
using Microsoft.AspNetCore.Mvc;

namespace Lab1_G5.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoCedulaController : ControllerBase
    {
        [HttpGet]
        public IActionResult Listar()
        {
            return Ok("Endpoint TipoCedula funcionando");
        }

        [HttpPost]
        public IActionResult Insertar([FromBody] TTipoCedula tipoCedula)
        {
            return Ok(tipoCedula);
        }
    }
}