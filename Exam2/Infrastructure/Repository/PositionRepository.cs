using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repository;

public class PositionRepository(Database database):IPositionRepository
{
    private Database database1 = database;

    public async Task<bool> AddPosition(Position position)
    {
        using var conn=database1.Connection();
        var query = "insert into Position(Title,MinSalary,MaxSalary) values(@Title,@MinSalary,@MaxSalary)";
        var res = await conn.ExecuteAsync(query,position);
        return res>0;
    }

    public async Task<bool> DeletePosition(int id)
    {
        using var conn=database1.Connection();
        var query = "delete from Position where id=@id";
        var res = await conn.ExecuteAsync(query,new {id});
        return res>0;
    }

    public async Task<Position> GetPosition(int id)
    {
        using var conn=database1.Connection();
        var query = "select * from Position where id=@id";
        var res = await conn.QuerySingleOrDefaultAsync<Position>(query,new{id});
        return res!;
    }

    public async Task<List<Position>> GetPositions()
    {
        using var conn=database1.Connection();
        var query = await conn.QueryAsync<Position>("select * from Position");
        return query.ToList();
    }

    public async Task<bool> UpdatePosition(int id, Position position)
    {
        using var conn=database1.Connection();
        var query = "update Position set Title=@Title,MinSalary=@MinSalary,MaxSalary=@MaxSalary where id=@id";
        var res = await conn.ExecuteAsync(query,new {id,position.Title,position.MinSalary,position.MaxSalary});
        return res>0;
    }
}
