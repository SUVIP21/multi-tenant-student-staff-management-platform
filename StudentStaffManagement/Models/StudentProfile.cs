namespace StudentStaffManagementSystem.Models;

/*
StudentProfile stores information specifically related to a student.
Authentication information stays in ApplicationUser
*/

public class StudentProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public string StudentNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Programme { get; set; } = string.Empty;
    public DateTime EnrolmentDate { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<FinancialRecord> FinancialRecords { get; set; } = new List<FinancialRecord>();
}