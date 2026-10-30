using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StudentStaffManagementSystem.Controllers;

/// <summary>
/// Temporary security testing endpoints.
///
/// These endpoints help us confirm that JWT authentication
/// and role-based authorization are functioning correctly.
///
/// We can remove or repurpose this controller later.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    /// <summary>
    /// Anyone with a valid JWT can access this endpoint.
    /// </summary>
    [HttpGet("authenticated")]
    [Authorize]
    public IActionResult Authenticated()
    {
        return Ok(new
        {
            message = "You are authenticated."
        });
    }

    /// <summary>
    /// Only Admin users can access this endpoint.
    /// </summary>
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly()
    {
        return Ok(new
        {
            message = "You have Admin access."
        });
    }

    /// <summary>
    /// Only Staff users can access this endpoint.
    /// </summary>
    [HttpGet("staff")]
    [Authorize(Roles = "Staff")]
    public IActionResult StaffOnly()
    {
        return Ok(new
        {
            message = "You have Staff access."
        });
    }

    /// <summary>
    /// Only Student users can access this endpoint.
    /// </summary>
    [HttpGet("student")]
    [Authorize(Roles = "Student")]
    public IActionResult StudentOnly()
    {
        return Ok(new
        {
            message = "You have Student access."
        });
    }
}