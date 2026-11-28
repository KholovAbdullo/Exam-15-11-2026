using System.Net;
using Application.DTOs.LeaveRequest;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;


namespace Application.Service;

public class LeaveRequestService(ILeaveRequestRepository leaveRequestRepository):ILeaveRequestService
{
    private ILeaveRequestRepository leave = leaveRequestRepository;

    public async Task<ApiResponse<bool>> AddLeaveRequest(CreateLeaveRequestDto leaveRequest)
    {
        var leaves = new LeaveRequest()
        {
            EmployeeId = leaveRequest.EmployeeId,
            LeaveType = leaveRequest.LeaveType,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Reason = leaveRequest.Reason
        };

        var res = await leave.AddLeaveRequest(leaves);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Added!",res);
    }

    public async Task<ApiResponse<bool>> DeleteLeaveRequest(int id)
    {
        var res = await leave.DeleteLeaveRequest(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "delete!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Delete!", res);
    }

    public async Task<ApiResponse<LeaveRequestDto>> GetLeaveRequest(int id)
    {
        var res = await leave.GetLeaveRequest(id);
        if (res == null)
        {
            return new ApiResponse<LeaveRequestDto>(HttpStatusCode.NotFound, "LeaveRequest not found!",null!);
        }

        var leaves = new LeaveRequestDto()
        {
            Id=res.id,
            EmployeeId=res.EmployeeId,
            LeaveType=res.LeaveType,
            StartDate=res.StartDate,
            EndDate=res.EndDate,
            Status=res.Status,
            Reason=res.Reason,
            CreatedAt=res.CreatedAt
        };

        return new ApiResponse<LeaveRequestDto>(HttpStatusCode.OK, "LeaveRequest!",leaves);
    }

    public async Task<ApiResponse<LeaveRequest>> GetLeaveRequestAsync(int id)
    {
        var res = await leave.GetLeaveRequestAsync(id);
        if (res == null)
        {
            return new ApiResponse<LeaveRequest>(HttpStatusCode.NotFound, "LeaveRequest");
        }

        return new ApiResponse<LeaveRequest>(HttpStatusCode.OK, "LeaveRequest",res);
    }


    public async Task<PagedResponse<List<LeaveRequestDto>>> GetLeaveRequests(LeaveRequestFilter? filter)
    {
        filter ??= new LeaveRequestFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
        var (leaveRequest, totalRecords) = await leave.GetLeaveRequests(filter);
        var leaves = leaveRequest.Select(l => new LeaveRequestDto
        {
            Id = l.id,
            EmployeeId = l.EmployeeId,
            LeaveType = l.LeaveType,
            StartDate = l.StartDate,
            EndDate = l.EndDate,
            Status = l.Status,
            Reason = l.Reason,
            CreatedAt = l.CreatedAt
        }).ToList();

        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<LeaveRequestDto>>(HttpStatusCode.OK,"List LeaveRequests!",leaves,totalRecords,filter.Page,filter.PageSize,totalPages);
    }

    public async Task<ApiResponse<List<LeaveRequest>>> GetLeaveRequestsAsync()
    {
        var res = await leave.GetLeaveRequestsAsync();
        return new ApiResponse<List<LeaveRequest>>(HttpStatusCode.OK, "List LeaveRequests!",res);
    }


    public async Task<ApiResponse<bool>> UpdateLeaveRequest(int id, UpdateLeaveRequestDto leaveRequest)
    {
        var leaves = new LeaveRequest()
        {
            LeaveType = leaveRequest.LeaveType,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Reason = leaveRequest.Reason
        };

        var res = await leave.UpdateLeaveRequest(id,leaves);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Update!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Update!",res);
    }

}
