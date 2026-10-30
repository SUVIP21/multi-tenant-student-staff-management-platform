using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentStaffManagementSystem.Data;
using StudentStaffManagementSystem.Models;
using StudentStaffManagementSystem.Services;
using System.Text.Json;

namespace StudentStaffManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DataController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TenantService _tenantService;
    private readonly AuditService _auditService;
    private readonly PasswordService _passwordService;

    public DataController(AppDbContext context, TenantService tenantService, AuditService auditService, PasswordService passwordService)
    {
        _context = context;
        _tenantService = tenantService;
        _auditService = auditService;
        _passwordService = passwordService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardStats()
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();
        string role = _tenantService.GetCurrentRole();

        var studentCount = await _context.StudentProfile
            .Include(s => s.User)
            .Where(s => s.User!.InstitutionId == institutionId)
            .CountAsync();

        var staffCount = await _context.StaffProfile
            .Include(s => s.User)
            .Where(s => s.User!.InstitutionId == institutionId)
            .CountAsync();

        var courseCount = await _context.Course
            .Where(c => c.InstitutionId == institutionId)
            .CountAsync();

        return Ok(new
        {
            role,
            studentCount,
            staffCount,
            courseCount
        });
    }

    [HttpGet("courses")]
    public async Task<IActionResult> GetCourses()
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();
        var courses = await _context.Course
            .Where(c => c.InstitutionId == institutionId)
            .ToListAsync();
        return Ok(courses);
    }

    [HttpPost("courses")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> CreateCourse([FromBody] Course courseDto)
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();
        courseDto.InstitutionId = institutionId;

        _context.Course.Add(courseDto);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Create", $"Course: {courseDto.CourseCode}");

        return Ok(courseDto);
    }

    [HttpDelete("courses/{id}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();
        var course = await _context.Course.FirstOrDefaultAsync(c => c.CourseId == id && c.InstitutionId == institutionId);

        if (course == null) return NotFound(new { message = "Course not found." });

        _context.Course.Remove(course);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Delete", $"Course: {course.CourseCode}");

        return Ok(new { message = "Course deleted successfully." });
    }

    [HttpGet("students")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> GetStudents()
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();
        var students = await _context.StudentProfile
            .Include(s => s.User)
            .Where(s => s.User!.InstitutionId == institutionId)
            .Select(s => new
            {
                s.Id,
                UserId = s.UserId,
                s.StudentNumber,
                s.FirstName,
                s.LastName,
                s.Programme,
                Email = s.User!.Email,
                Status = s.User.Status
            })
            .ToListAsync();

        return Ok(students);
    }

    [HttpPost("students")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto dto)
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();

        var user = new ApplicationUser
        {
            InstitutionId = institutionId,
            Email = dto.Email,
            PasswordHash = _passwordService.HashPassword(dto.Password),
            Role = "Student",
            Status = "Active",
            StudentProfile = new StudentProfile
            {
                StudentNumber = dto.StudentNumber,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Programme = dto.Programme,
                EnrolmentDate = DateTime.UtcNow
            }
        };

        _context.ApplicationUser.Add(user);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Create", $"Student: {dto.StudentNumber}");

        return Ok(new { message = "Student created successfully" });
    }

    [HttpDelete("students/{userId}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> DeleteStudent(int userId)
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();
        var user = await _context.ApplicationUser
            .Include(u => u.StudentProfile)
            .FirstOrDefaultAsync(u => u.Id == userId && u.InstitutionId == institutionId && u.Role == "Student");

        if (user == null) return NotFound(new { message = "Student account not found." });

        _context.ApplicationUser.Remove(user);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Delete", $"Student Account: {user.Email}");

        return Ok(new { message = "Student deleted successfully." });
    }

    [HttpGet("staff")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetStaff()
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();
        var staffList = await _context.StaffProfile
            .Include(s => s.User)
            .Where(s => s.User!.InstitutionId == institutionId)
            .Select(s => new
            {
                s.Id,
                UserId = s.UserId,
                s.StaffNumber,
                s.FirstName,
                s.LastName,
                s.Department,
                s.Position,
                Email = s.User!.Email,
                Role = s.User.Role,
                Status = s.User.Status
            })
            .ToListAsync();

        return Ok(staffList);
    }

    [HttpPost("staff")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateStaff([FromBody] CreateStaffDto dto)
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();

        var user = new ApplicationUser
        {
            InstitutionId = institutionId,
            Email = dto.Email,
            PasswordHash = _passwordService.HashPassword(dto.Password),
            Role = dto.Role,
            Status = "Active",
            StaffProfile = new StaffProfile
            {
                StaffNumber = dto.StaffNumber,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Department = dto.Department,
                Position = dto.Position
            }
        };

        _context.ApplicationUser.Add(user);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Create", $"Staff/Admin User: {dto.Email}");

        return Ok(new { message = "Staff/Admin created successfully" });
    }

    [HttpDelete("staff/{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteStaff(int userId)
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();
        var user = await _context.ApplicationUser
            .Include(u => u.StaffProfile)
            .FirstOrDefaultAsync(u => u.Id == userId && u.InstitutionId == institutionId);

        if (user == null) return NotFound(new { message = "Staff/Admin account not found." });

        int currentLoggedInUserId = _tenantService.GetCurrentUserId();
        if (user.Id == currentLoggedInUserId)
        {
            return BadRequest(new { message = "You cannot delete your own currently active account." });
        }

        _context.ApplicationUser.Remove(user);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Delete", $"Staff/Admin Account: {user.Email}");

        return Ok(new { message = "Staff/Admin deleted successfully." });
    }

    [HttpGet("audit-logs")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAuditLogs()
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();
        var logs = await _context.AuditLog
            .Include(a => a.User)
            .Where(a => a.User!.InstitutionId == institutionId)
            .OrderByDescending(a => a.Timestamp)
            .Select(a => new
            {
                a.LogId,
                UserEmail = a.User != null ? a.User.Email : "System / Deleted",
                a.Action,
                a.EntityAffected,
                a.Timestamp
            })
            .Take(50)
            .ToListAsync();

        return Ok(logs);
    }

    [HttpGet("backup")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> BackupDatabase()
    {
        int institutionId = _tenantService.GetCurrentInstitutionId();

        var institution = await _context.Institutions.FindAsync(institutionId);
        var courses = await _context.Course.Where(c => c.InstitutionId == institutionId).ToListAsync();
        var students = await _context.StudentProfile.Include(s => s.User).Where(s => s.User!.InstitutionId == institutionId).ToListAsync();

        var backupData = new
        {
            Institution = institution,
            ExportDate = DateTime.UtcNow,
            Courses = courses,
            Students = students
        };

        await _auditService.LogAsync("Backup", "System Database Backup Exported");

        return File(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(backupData, new JsonSerializerOptions { WriteIndented = true })),
            "application/json",
            $"backup_tenant_{institutionId}_{DateTime.UtcNow:yyyyMMdd}.json");
    }
}

public class CreateStudentDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Programme { get; set; } = string.Empty;
}

public class CreateStaffDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string StaffNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Role { get; set; } = "Staff";
}