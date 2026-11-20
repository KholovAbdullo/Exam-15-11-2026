using System.ComponentModel.DataAnnotations;
using Application.DTOs.Employee;

namespace Application.DTOs.Position;

public class PositionDto
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = null!;
    [Range(0,double.MaxValue)]
    public decimal MinSalary { get; set; }
    [Range(0,double.MaxValue)]
    public decimal MaxSalary { get; set; }
    public List<EmployeeDto> Employees { get; set; }=[];
}
