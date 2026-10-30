namespace StudentStaffManagementSystem.Models;

/*
Enrollment resloves the many-to-many relationships:
Student <------> Course
A student can take many courses.
A course can have many students
*/

public class Enrollment{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public StudentProfile? Student { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime DateEnrolled { get; set; } 
}
