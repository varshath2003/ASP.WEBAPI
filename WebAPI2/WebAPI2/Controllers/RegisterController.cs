using Microsoft.AspNetCore.Mvc;
using WEBAPI2.Models;

[Route("api/[controller]")]
[ApiController]
public class RegisterController : ControllerBase
{
    RegisterRepository obj;

    public RegisterController(RegisterRepository s_obj)
    {
        obj = s_obj;
    }
    [HttpPost]
    public void Post(Register p)
    {
        obj.AddRecord(p);
    }
}
