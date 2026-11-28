using System.Net;
using Application.DTOs.Position;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Service;

public class PositionService(IPositionRepository positionRepository):IPositionService
{
    private IPositionRepository Position = positionRepository;

    public async Task<ApiResponse<bool>> AddPosition(CreatePositionDto position)
    {
        var positions = new Position()
        {
            Title=position.Title,
            MinSalary=position.MinSalary,
            MaxSalary=position.MaxSalary
        };

        var res = await Position.AddPosition(positions);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Added!",res);
    }

    public async Task<ApiResponse<bool>> DeletePosition(int id)
    {
        var res = await Position.DeletePosition(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Delete!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Delete!",res);
    }

    public async Task<ApiResponse<PositionDto>> GetPosition(int id)
    {
        var res = await Position.GetPosition(id);
        if (res == null)
        {
            return new ApiResponse<PositionDto>(HttpStatusCode.NotFound, "Position not found!",null!);
        }

        var position = new PositionDto()
        {
            Id=res.id,
            Title=res.Title,
            MinSalary=res.MinSalary,
            MaxSalary=res.MaxSalary
        };

        return new ApiResponse<PositionDto>(HttpStatusCode.OK, "Position!",position);
    }

    public async Task<PagedResponse<List<PositionDto>>> GetPositions(PositionFilter? filter)
    {
        filter ??= new PositionFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
        var (positions, totalRecords) = await Position.GetPositions(filter);
        var position = positions.Select(p => new PositionDto
        {
            Id = p.id,
            Title = p.Title,
            MinSalary = p.MinSalary,
            MaxSalary = p.MaxSalary
        }).ToList();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<PositionDto>>(HttpStatusCode.OK,"List Positions!",position,totalRecords,filter.Page,filter.PageSize,totalPages);
    }

    public async Task<ApiResponse<bool>> UpdatePosition(int id, UpdatePositionDto position)
    {
         var positions = new Position()
        {
            Title=position.Title,
            MinSalary=position.MinSalary,
            MaxSalary=position.MaxSalary
        };

        var res = await Position.UpdatePosition(id,positions);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "update!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error update!",res);
    }
}
