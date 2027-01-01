using Microsoft.AspNetCore.Mvc;
namespace StudentService.Controller.Controllers;
[ApiController]
[Route("api/status")]
public sealed class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { Service = "StudentService", Status = "Running" });
}