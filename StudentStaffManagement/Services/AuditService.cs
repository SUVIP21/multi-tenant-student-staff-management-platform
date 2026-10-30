using StudentStaffManagementSystem.Data;
using StudentStaffManagementSystem.Models;

namespace StudentStaffManagementSystem.Services;

/// <summary>
/// Central service for recording important system actions.
///
/// This creates the audit trail required by the project.
///
/// Examples:
/// - User logged in
/// - Student created
/// - Student updated
/// - Staff deactivated
/// - Course created
///
/// The AuditLog table should be treated as an append-only history.
/// </summary>
public class AuditService
{
    private readonly AppDbContext _context;
    private readonly TenantService _tenantService;

    public AuditService(
        AppDbContext context,
        TenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    public async Task LogAsync(
        string action,
        string entityAffected)
    {
        int userId = _tenantService.GetCurrentUserId();

        var auditLog = new AuditLog
        {
            Id = userId,
            Action = action,
            EntityAffected = entityAffected,
            Timestamp = DateTime.UtcNow
        };

        _context.AuditLog.Add(auditLog);

        await _context.SaveChangesAsync();
    }
}