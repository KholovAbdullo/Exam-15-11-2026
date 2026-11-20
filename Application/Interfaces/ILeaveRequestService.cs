using Application.DTOs.LeaveRequest;
using Application.Responses;
using Domain.Models;

namespace Application.Interfaces;

public interface ILeaveRequestService
{
    Task<ApiResponse<bool>> AddLeaveRequest(CreateLeaveRequestDto leaveRequest);
    Task<ApiResponse<bool>> UpdateLeaveRequest(int id,UpdateLeaveRequestDto leaveRequest);
    Task<ApiResponse<bool>> DeleteLeaveRequest(int id);
    Task<ApiResponse<LeaveRequestDto>> GetLeaveRequest(int id);
    Task<ApiResponse<List<LeaveRequestDto>>> GetLeaveRequests();
    Task<ApiResponse<LeaveRequest>> GetLeaveRequestAsync(int id);
    Task<ApiResponse<List<LeaveRequest>>> GetLeaveRequestsAsync();
}
