using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IPositionRepository
{
    Task<bool> AddPosition(Position position);
    Task<bool> UpdatePosition(int id,Position position);
    Task<bool> DeletePosition(int id);
    Task<Position> GetPosition(int id);
    Task<(List<Position> positions, int TotalCount)> GetPositions(PositionFilter filter);
}
