using Microsoft.EntityFrameworkCore;
using StudentStaffManagementSystem.Models;

namespace StudentStaffManagementSystem.Data;

/*
AppDbContext is the bridge between our C# Objects and the MySQL database
Entity Framework Core translates LINQ/C# queries into SQL queries for us
*/

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Institution> Institutions => Set<Institution>();
    public DbSet<ApplicationUser> ApplicationUser => Set<ApplicationUser>();
    public DbSet<StudentProfile> StudentProfile => Set<StudentProfile>();
    public DbSet<StaffProfile> StaffProfile => Set<StaffProfile>();
    public DbSet<Course> Course => Set<Course>();
    public DbSet<Enrollment> Enrollment => Set<Enrollment>();
    public DbSet<FinancialRecord> FinancialRecord => Set<FinancialRecord>();
    public DbSet<AuditLog> AuditLog => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        /*Email must be unique-this prevents duplicate login accounts*/
        modelBuilder.Entity<ApplicationUser>().HasIndex(u => u.Email).IsUnique();

        /*Student numbers must be unique*/
        modelBuilder.Entity<StudentProfile>().HasIndex(s => s.StudentNumber).IsUnique();

        /*Staff numbers must be unique*/
        modelBuilder.Entity<StaffProfile>().HasIndex(s => s.StaffNumber).IsUnique();

        /*Course code should be unique within an institution.
        Two different institutions could theoretically have the same course code, so the unique index contains both InstitutionId and CourseCode*/
        modelBuilder.Entity<Course>().HasIndex(c => new { c.InstitutionId, c.CourseCode }).IsUnique();

        /*One user has one StudentProfile (at most)*/
        modelBuilder.Entity<ApplicationUser>().HasOne(u => u.StudentProfile).WithOne(s => s.User).HasForeignKey<StudentProfile>(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        /*One user has one StaffProfile (at most)*/
        modelBuilder.Entity<ApplicationUser>().HasOne(u => u.StaffProfile).WithOne(s => s.User).HasForeignKey<StaffProfile>(s => s.UserId).OnDelete(DeleteBehavior.Cascade);

        /*Institution -> Users*/
        modelBuilder.Entity<ApplicationUser>().HasOne(u => u.Institution).WithMany(i => i.Users).HasForeignKey(u => u.InstitutionId).OnDelete(DeleteBehavior.Restrict);
        /*Institution -> courses*/
        modelBuilder.Entity<Course>().HasOne(c => c.Institution).WithMany(i => i.Courses).HasForeignKey(c => c.InstitutionId).OnDelete(DeleteBehavior.Restrict);
        /*Student -> Enrollment*/
        modelBuilder.Entity<Enrollment>().HasOne(e => e.Student).WithMany(s => s.Enrollments).HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        /*Course -> Enrollment*/
        modelBuilder.Entity<Enrollment>().HasOne(e => e.Course).WithMany(c => c.Enrollments).HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
        /*Student -> Financial Records*/
        modelBuilder.Entity<FinancialRecord>().HasOne(f => f.Student).WithMany(s => s.FinancialRecords).HasForeignKey(f => f.StudentId).OnDelete(DeleteBehavior.Cascade);
        /*Audit Log -> User
        Audit logs should remain even if related user is later deactivated, so we don't cascade delete*/
        modelBuilder.Entity<AuditLog>().HasOne(a => a.User).WithMany(u => u.AuditLogs).HasForeignKey(a => a.Id).OnDelete(DeleteBehavior.Restrict);

        /*Money should have two decimal places*/
        modelBuilder.Entity<FinancialRecord>().Property(f => f.Balance).HasPrecision(12, 2);
    }
}