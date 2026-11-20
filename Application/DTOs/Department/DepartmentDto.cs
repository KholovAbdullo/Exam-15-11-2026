using System.ComponentModel.DataAnnotations;
using Application.DTOs.Employee;

namespace Application.DTOs.Department;

public class DepartmentDto
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
    [MaxLength(500)]
    public string Description { get; set; }=null!;
    public DateTime CreatedAt { get; set; }
    public List<EmployeeDto> Employees { get; set; }=[];
}
