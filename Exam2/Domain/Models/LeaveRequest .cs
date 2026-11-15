using Domain.Enums;

namespace Domain.Models;

public class LeaveRequest
{
    public int id { get; set; }
    public int EmployeeId { get; set; }
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public LeaveStatus Status { get; set; }=LeaveStatus.Pending;
    public string Reason { get; set; }=null!;
    public DateTime CreatedAt { get; set; }
}

