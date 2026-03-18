using ClinicBooking.Api.Helper;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBooking.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ErrorController : ControllerBase
{
    [HttpGet("{statusCode:int}")]
    public ActionResult ErrorByRoute(int statusCode)
    {
        return new ObjectResult(new ResponseApi(statusCode));
    }

    [HttpGet]
    public ActionResult Error([FromQuery] int statusCod)
    {
        return new ObjectResult(new ResponseApi(statusCod));
    }
}

