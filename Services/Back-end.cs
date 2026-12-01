using Microsoft.AspNetCore.Mvc;

namespace ApiTeste.Controllers
{
    [ApiController]
    [Route("api/mensagem")]
    public class MensagemController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
        }
    }
}