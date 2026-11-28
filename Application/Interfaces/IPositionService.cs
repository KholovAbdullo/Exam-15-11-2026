using Application.DTOs.Position;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface IPositionService
{
    Task<ApiResponse<bool>> AddPosition(CreatePositionDto position);
    Task<ApiResponse<bool>> UpdatePosition(int id,UpdatePositionDto position);
    Task<ApiResponse<bool>> DeletePosition(int id);
    Task<ApiResponse<PositionDto>> GetPosition(int id);
    Task<PagedResponse<List<PositionDto>>> GetPositions(PositionFilter? filter);
}
