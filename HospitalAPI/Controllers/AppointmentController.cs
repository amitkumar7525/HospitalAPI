using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AppointmentController : ControllerBase
{
    private readonly AppointmentService _service;

    public AppointmentController(AppointmentService service)
    {
        _service = service;
    }

    // Book Appointment
    [Authorize(Roles = "Admin,User")]
    [HttpPost]
    public IActionResult Book(Appointment appt)
    {
        _service.Book(appt);
        return Ok("Appointment Booked");
    }

    // Get All
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_service.GetAll());
    }
}
