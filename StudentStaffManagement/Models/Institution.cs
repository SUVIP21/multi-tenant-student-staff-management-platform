namespace StudentStaffManagementSystem.Models;

/*
This represents the tenant in our SaaS application.
The system must support multiple institutions while keeping their information isolated
Almost every important record eventually belongs to an institution
*/

public class Institution {
    public int InstitutionId{ get; set; }
    public string Name { get; set; } = string.Empty;
    public string SubscriptionTier { get; set; } = "Development";
    public string Status { get; set; } = "Active";

    //Navigation Properties
    //These allow Entity Framework to understand the relatioships
    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}