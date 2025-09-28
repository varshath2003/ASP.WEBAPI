using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Webapi1.Models;

namespace Webapi1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly IRegisterRepository _repository;

        public RegisterController(IRegisterRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var registers = await _repository.GetAllRegistersAsync();
            return Ok(registers);
        }
    }
}
