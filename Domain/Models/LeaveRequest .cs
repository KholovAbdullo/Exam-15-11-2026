using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Models;

public class LeaveRequest
{
    [Key]
    public int id { get; set; }
    
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }=null!;

    [Required]
    public LeaveType LeaveType { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [Required]
    public LeaveStatus Status { get; set; }=LeaveStatus.Pending;

    [MaxLength(500)]
    public string Reason { get; set; }=null!;
    public DateTime CreatedAt { get; set; }
}

