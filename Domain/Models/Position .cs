using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Position
{
    [Key]
    public int id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Title { get; set; }=null!;

    [Range(0,double.MaxValue)]
    public decimal MinSalary { get; set; }

    [Range(0,double.MaxValue)]
    public decimal MaxSalary { get; set; }

    public List<Employee> Employees { get; set; }=[];
}
