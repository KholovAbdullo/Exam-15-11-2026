using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Employee;

public class UpdateEmployeeDto
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = null!;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
    [MaxLength(30)]
    public string Phone { get; set; }=null!;
    
    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }
    public int DepartmentId { get; set; }
    public int PositionId { get; set; }
}
