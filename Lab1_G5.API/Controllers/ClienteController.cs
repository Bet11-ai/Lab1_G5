using Lab1_G5.Dominio.EntidadesTipadas;
using Lab1_G5.Dominio.InterfazLN;
using Microsoft.AspNetCore.Mvc;

namespace Lab1_G5.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteLN _clienteLN;

        public ClienteController(IClienteLN clienteLN)
        {
            _clienteLN = clienteLN;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            var resultado = _clienteLN.Listar();
            return Ok(resultado);
        }

        [HttpPost]
        public IActionResult Insertar([FromBody] TCliente cliente)
        {
            var resultado = _clienteLN.Insertar(cliente);
            return Ok(resultado);
        }
    }
}