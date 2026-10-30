namespace StudentStaffManagementSystem.Models;

/*
FinancialRecord stores individual financial transactions belonging to a student. These records can later feed the student's financial dashboard and statements
*/

public class FinancialRecord
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public StudentProfile? Student { get; set; }
    public decimal Balance { get; set; }
    public string Transactiontype { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
}