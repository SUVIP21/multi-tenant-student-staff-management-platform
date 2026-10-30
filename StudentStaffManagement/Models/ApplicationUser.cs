using System.ComponentModel.DataAnnotations.Schema;

namespace StudentStaffManagementSystem.Models;

/*
ApplicationUser represents the person's Login Account
The documentation separates the common User account from StudentProfile and StaffProfile.
This is what we are implementing here
*/

public class ApplicationUser
{
    public int Id { get; set; }

    //Every user belongs to exactly one institution 
    public int InstitutionId { get; set; }
    public Institution? Institution { get; set; }
    public string Email { get; set; } = string.Empty;

    /*
    We never store a plain text password
    PasswordHash will contain a PBKDF2 password hash
    */

    public string PasswordHash { get; set; } = string.Empty;

    /*
    Role is intentionally simple for the project 
    Administrator
    Staff
    Student
    */

    public string Role { get; set; } = "Student";
    public string Status { get; set; } = "Active";
    public StudentProfile? StudentProfile { get; set; }
    public StaffProfile? StaffProfile { get; set; }
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}