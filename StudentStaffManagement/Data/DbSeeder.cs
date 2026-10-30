using Microsoft.EntityFrameworkCore;
using StudentStaffManagementSystem.Models;
using StudentStaffManagementSystem.Services;

namespace StudentStaffManagementSystem.Data;

/// <summary>
/// Inserts development/demo data into the database.
///
/// This gives us realistic data to test:
/// - Multi-tenancy
/// - Admin login
/// - Staff login
/// - Student login
/// - Courses
/// - Enrolments
/// - Financial records
///
/// IMPORTANT:
/// This is development/demo seed data.
/// Real production passwords would never be hard-coded like this.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        PasswordService passwordService)
    {
        // Make sure the database exists and migrations have been applied.
        await context.Database.MigrateAsync();

        // 1)INSTITUTIONS / TENANTS
        if (!await context.Institutions.AnyAsync())
        {
            context.Institutions.AddRange(
                new Institution
                {
                    InstitutionId = 1,
                    Name = "Demo University",
                    SubscriptionTier = "Development",
                    Status = "Active"
                },
                new Institution
                {
                    InstitutionId = 2,
                    Name = "Example College",
                    SubscriptionTier = "Development",
                    Status = "Active"
                });

            await context.SaveChangesAsync();
        }

        // 2)USERS
        if (!await context.ApplicationUser.AnyAsync())
        {
            var admin = new ApplicationUser
            {
                InstitutionId = 1,
                Email = "admin@demo.edu",
                PasswordHash =
                    passwordService.HashPassword("Admin123!"),
                Role = "Admin",
                Status = "Active"
            };

            var staff = new ApplicationUser
            {
                InstitutionId = 1,
                Email = "staff@demo.edu",
                PasswordHash =
                    passwordService.HashPassword("Staff123!"),
                Role = "Staff",
                Status = "Active"
            };

            var student = new ApplicationUser
            {
                InstitutionId = 1,
                Email = "student@demo.edu",
                PasswordHash =
                    passwordService.HashPassword("Student123!"),
                Role = "Student",
                Status = "Active"
            };

            // This account belongs to a completely different institution.
            // We will use it later to demonstrate tenant isolation.
            var otherAdmin = new ApplicationUser
            {
                InstitutionId = 2,
                Email = "admin@examplecollege.edu",
                PasswordHash =
                    passwordService.HashPassword("Admin123!"),
                Role = "Admin",
                Status = "Active"
            };

            context.ApplicationUser.AddRange(
                admin,
                staff,
                student,
                otherAdmin);

            await context.SaveChangesAsync();

            // 3)STUDENT PROFILE
            // Keep a reference to the actual StudentProfile object.
            // This is important because Enrollment.StudentId and
            // FinancialRecord.StudentId reference the StudentProfile's
            // primary key, NOT the ApplicationUser's primary key.

            var studentProfile = new StudentProfile
            {
                UserId = student.Id,
                StudentNumber = "STU001",
                FirstName = "John",
                LastName = "Student",
                Programme = "Bachelor of Information Technology",
                EnrolmentDate = new DateTime(2026, 1, 15)
            };

            context.StudentProfile.Add(studentProfile);

            // 4)STAFF PROFILE
            context.StaffProfile.Add(
                new StaffProfile
                {
                    UserId = staff.Id,
                    StaffNumber = "STAFF001",
                    FirstName = "Jane",
                    LastName = "Lecturer",
                    Department = "Information Technology",
                    Position = "Senior Lecturer"
                });

            await context.SaveChangesAsync();

            // 5)COURSES
            var databaseCourse = new Course
            {
                InstitutionId = 1,
                CourseCode = "ITP700",
                CourseName = "IT Project"
            };

            var programmingCourse = new Course
            {
                InstitutionId = 1,
                CourseCode = "PRG700",
                CourseName = "Advanced Programming"
            };

            var otherCollegeCourse = new Course
            {
                InstitutionId = 2,
                CourseCode = "BUS101",
                CourseName = "Business Fundamentals"
            };

            context.Course.AddRange(
                databaseCourse,
                programmingCourse,
                otherCollegeCourse);

            await context.SaveChangesAsync();

            // 6)ENROLMENT
            // Enrollment.StudentId refers to the StudentProfile's
            // primary key, so we use studentProfile.Id here.
            //
            // It does NOT refer directly to ApplicationUser.UserId.
            context.Enrollment.Add(
            new Enrollment
            {
                StudentId = studentProfile.Id,
                CourseId = databaseCourse.CourseId,
                Status = "Active",
                DateEnrolled = DateTime.UtcNow
            });

            // 7)FINANCIAL RECORD
            // FinancialRecord.StudentId also references the
            // StudentProfile primary key.
            context.FinancialRecord.Add(
            new FinancialRecord
            {
                StudentId = studentProfile.Id,
                Balance = 15000.00m,
                Transactiontype = "Outstanding Balance",
                TransactionDate = DateTime.UtcNow
            });
        }
    }
}