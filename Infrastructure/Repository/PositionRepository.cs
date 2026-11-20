using Dapper;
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

    public async Task<List<Position>> GetPositions()
    {
        return await database1.Positions.ToListAsync();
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
