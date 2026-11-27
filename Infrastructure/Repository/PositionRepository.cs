using Dapper;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class PositionRepository(Database database):IPositionRepository
{
    private Database database1 = database;

    public async Task<bool> AddPosition(Position position)
    {
        database1.Positions.Add(position);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeletePosition(int id)
    {
        var res = await database1.Positions.FirstOrDefaultAsync(x=>x.id==id);
        if (res != null)
        {
            database1.Positions.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<Position> GetPosition(int id)
    {
        var res = await database1.Positions.FirstOrDefaultAsync(x=>x.id==id);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<List<Position>> GetPositions(PositionFilter filter)
    {
        var res = database1.Positions.Include(x=>x.Employees).AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            res=res.Where(x=>x.Title.ToLower().Contains(filter.Title.ToLower()));
        }

        if (filter.MaxSalary.HasValue)
        {
            res=res.Where(x=>x.MaxSalary<=filter.MaxSalary.Value);
        }

        if (filter.MinSalary.HasValue)
        {
            res=res.Where(x=>x.MinSalary>=filter.MinSalary.Value);
        }

        return await res.ToListAsync();
    }

    public async Task<bool> UpdatePosition(int id, Position position)
    {
        var res = await database1.Positions.FirstOrDefaultAsync(x=>x.id==id);
        if (res != null)
        {
            res.Title=position.Title;
            res.MinSalary=position.MinSalary;
            res.MaxSalary=position.MaxSalary;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

}
