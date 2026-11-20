using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models;

public class Employee
{

    [Key]
    public int id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; }=null!;

    [MaxLength(100)]
    public string LastName { get; set; }=null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; }=null!;

    [MaxLength(30)]
    public string Phone { get; set; }=null!;

    public DateTime HireDate { get; set; }

    [Range(0,double.MaxValue)]
    public decimal Salary { get; set; }

    public bool IsActive { get; set; }=true;
    
    public int DepartmentId { get; set; }
    public Department Department { get; set; }=null!;

    public int PositionId { get; set; }
    public Position Position { get; set; }=null!;

    public List<LeaveRequest> LeaveRequests { get; set; }=[];
}
