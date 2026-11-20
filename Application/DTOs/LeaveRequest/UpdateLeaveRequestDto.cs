using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.LeaveRequest;

public class UpdateLeaveRequestDto
{
    [Required]
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [MaxLength(500)]
    public string Reason { get; set; } = null!;
}
