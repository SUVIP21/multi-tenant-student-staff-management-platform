namespace StudentStaffManagementSystem.Models;

/*
Append-only record of importatn system actions
Requirements call for:
user
action
affected entity
timestamp

We will use this whenever important records are created, updated, deactivated, or other administrative actions occur
*/

public class AuditLog
{
    public int LogId { get; set; }
    public int Id { get; set; }
    public ApplicationUser? User { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityAffected { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}