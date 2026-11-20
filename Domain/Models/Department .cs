using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Department
{
    [Key]
    public int id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }=null!;

    [MaxLength(500)]
    public string Description { get; set; }=null!;
    
    public DateTime CreatedAt { get; set; }

    public List<Employee> Employees { get; set; }=[];
}
