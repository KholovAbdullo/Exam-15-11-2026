using Application.DTOs.LeaveRequest;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LeaveRequestController(ILeaveRequestService leaveRequestService, ILogger<LeaveRequestController> logger) : ControllerBase
{
    private ILeaveRequestService service = leaveRequestService;
    private ILogger<LeaveRequestController> loggerservic = logger;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddLeaveRequest(CreateLeaveRequestDto leaveRequest)
    {
        loggerservic.LogInformation("Added new LeaveRequest!");
        return await service.AddLeaveRequest(leaveRequest);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateLeaveRequest(int id,UpdateLeaveRequestDto leaveRequest)
    {
        loggerservic.LogInformation("Update LeaveRequest id:{id}",id);
        return await service.UpdateLeaveRequest(id,leaveRequest);
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeleteLeaveRequest(int id)
    {
        loggerservic.LogInformation("Delete LeaveRequest id{id}",id);
        return await service.DeleteLeaveRequest(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<LeaveRequestDto>> GetLeaveRequest(int id)
    {
         loggerservic.LogInformation("Get LeaveRequest id{id}",id);
        return await service.GetLeaveRequest(id);
    }

    [HttpGet]
    public async Task<ApiResponse<List<LeaveRequestDto>>> GetLeaveRequests([FromQuery]LeaveRequestFilter filter)
    {
        loggerservic.LogInformation("Get All LeaveRequests!");
        return await service.GetLeaveRequests(filter);
    }

    [HttpGet("async/{id:int}")]
    public async Task<ApiResponse<LeaveRequest>> GetLeaveRequestAsync(int id)
    {
        return await service.GetLeaveRequestAsync(id);
    }

    [HttpGet("async")]
    public async Task<ApiResponse<List<LeaveRequest>>> GetLeaveRequestsAsync()
    {
        return await service.GetLeaveRequestsAsync();
    }
}
