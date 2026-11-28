using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface ILeaveRequestRepository
{
    Task<bool> AddLeaveRequest(LeaveRequest leaveRequest);
    Task<bool> UpdateLeaveRequest(int id,LeaveRequest leaveRequest);
    Task<bool> DeleteLeaveRequest(int id);
    Task<LeaveRequest> GetLeaveRequest(int id);
    Task<(List<LeaveRequest> leaveRequests, int TotalCount)> GetLeaveRequests(LeaveRequestFilter filter);
    Task<LeaveRequest> GetLeaveRequestAsync(int id);
    Task<List<LeaveRequest>> GetLeaveRequestsAsync();
}
