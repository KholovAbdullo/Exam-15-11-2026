using System.ComponentModel.DataAnnotations;
using Application.DTOs.LeaveRequest;

namespace Application.DTOs.Employee;

public class EmployeeDto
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
    public int PositionId { get; set; }
    public List<LeaveRequestDto> LeaveRequests { get; set; }=[];
}
