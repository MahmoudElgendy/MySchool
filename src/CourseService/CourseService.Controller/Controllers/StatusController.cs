using Microsoft.AspNetCore.Mvc;
namespace CourseService.Controller.Controllers;
[ApiController]
[Route("api/status")]
public sealed class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { Service = "CourseService", Status = "Running" });
}