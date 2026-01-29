using Microsoft.AspNetCore.Mvc;

namespace ccv.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private static readonly List<string> Events = new()
    {
        "Sunday Service - 9:00 AM",
        "Youth Night - Wednesday 6:30 PM"
    };

    [HttpGet]
    public IActionResult GetAll() => Ok(Events);

    public record CreateEventRequest(string Name);

    [HttpPost]
    public IActionResult Create([FromBody] CreateEventRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Event name is required.");

        Events.Add(request.Name);
        return Ok(new { message = "Created", name = request.Name });
    }
}