using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repository;

public class DepartmentRepository(Database database):IDepartmentRepository
{
    private Database database1 = database;

    public async Task<bool> AddDepartment(Department department)
    {
        using var conn = database1.Connection();
        var query = "insert into Department(Name,Description,CreatedAt) values(@Name,@Description,@CreatedAt)";
        var res = await conn.ExecuteAsync(query,department);
        return res>0;
    }

    public async Task<bool> DeleteDepartment(int id)
    {
        using var conn = database1.Connection();
        var query = "delete from Department where id=@id";
        var res = await conn.ExecuteAsync(query,new {id});
        return res>0;
    }

    public async Task<Department> GetDepartment(int id)
    {
        using var conn=database1.Connection();
        var query = "select * from Department where id=@id";
        var res = await conn.QuerySingleOrDefaultAsync<Department>(query,new{id});
        return res!;
    }

    public async Task<List<Department>> GetDepartments()
    {
        using var conn=database1.Connection();
        var query = await conn.QueryAsync<Department>("select * from Department");
        return query.ToList();
    }

    public async Task<bool> UpdateDepartment(int id,Department department)
    {
        using var conn = database1.Connection();
        var query = "update Department set Name=@Name,Description=@Description,CreatedAt=@CreatedAt where id=@id";
        var res = await conn.ExecuteAsync(query,new {id,department.Name,department.Description,department.CreatedAt});
        return res>0;
    }

}
