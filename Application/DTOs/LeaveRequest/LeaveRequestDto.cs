using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.LeaveRequest;

public class LeaveRequestDto
{
    [Key]
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    [Required]
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    [Required]
    public LeaveStatus Status { get; set; }
    [MaxLength(500)]
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}
