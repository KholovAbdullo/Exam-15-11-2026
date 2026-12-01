using Application.DTOs.Position;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PositionController(IPositionService positionService,ILogger<PositionController> logger) : ControllerBase
{
    private IPositionService service = positionService;
    private ILogger<PositionController> loggerservice = logger;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddPosition(CreatePositionDto position)
    {
        loggerservice.LogInformation("Added new Position!");
        return await service.AddPosition(position);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdatePosition(int id,UpdatePositionDto position)
    {
        loggerservice.LogInformation("Update Position id{id}",id);
        return await service.UpdatePosition(id,position);
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeletePosition(int id)
    {
        loggerservice.LogInformation("Delete Position id{id}",id);
        return await service.DeletePosition(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<PositionDto>> GetPosition(int id)
    {
        loggerservice.LogInformation("Get Position id{id}",id);
        return await service.GetPosition(id);
    }

    [HttpGet]
    public async Task<ApiResponse<List<PositionDto>>> GetPositions([FromQuery]PositionFilter filter)
    {
        loggerservice.LogInformation("Get all Positions!");
        return await service.GetPositions(filter);
    }
}
