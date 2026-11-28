using Application.DTOs.LeaveRequest;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface ILeaveRequestService
{
    Task<ApiResponse<bool>> AddLeaveRequest(CreateLeaveRequestDto leaveRequest);
    Task<ApiResponse<bool>> UpdateLeaveRequest(int id,UpdateLeaveRequestDto leaveRequest);
    Task<ApiResponse<bool>> DeleteLeaveRequest(int id);
    Task<ApiResponse<LeaveRequestDto>> GetLeaveRequest(int id);
    Task<PagedResponse<List<LeaveRequestDto>>> GetLeaveRequests(LeaveRequestFilter? filter);
    Task<ApiResponse<LeaveRequest>> GetLeaveRequestAsync(int id);
    Task<ApiResponse<List<LeaveRequest>>> GetLeaveRequestsAsync();
}
