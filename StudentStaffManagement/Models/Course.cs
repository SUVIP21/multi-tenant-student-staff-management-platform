namespace StudentStaffManagementSystem.Models;

/*
Courses belong to an institution
Institution A must never be able to see Instituion B's courses
*/

public class Course {
    public int CourseId { get; set; }
    public int InstitutionId { get; set; }
    public Institution? Institution { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}