using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repository;

public class EmployeeRepository(Database database):IEmployeeRepository
{
    private Database database1 = database;

    public async Task<bool> AddEmployee(Employee employee)
    {
        using var conn = database1.Connection();
        var query = "insert into Employee(FirstName,LastName,Email,Phone,HireDate,Salary,IsActive,DepartmentId,PositionId) values(@FirstName,@LastName,@Email,@Phone,@HireDate,@Salary,@IsActive,@DepartmentId,@PositionId)";
        var res = await conn.ExecuteAsync(query,employee);
        return res>0;
    }

    public async Task<bool> DeleteEmployee(int id)
    {
        using var conn = database1.Connection();
        var query = "delete from Employee where id=@id";
        var res = await conn.ExecuteAsync(query,new {id});
        return res>0;
    }

    public async Task<bool> EmployeePatch(int id)
    {
        using var conn=database1.Connection();
        var query = "update Employee set IsActive=false where id=@id";
        var res = await conn.ExecuteAsync(query,new{id});
        return res>0;
    }
    public async Task<Employee> GetEmployee(int id)
    {
        using var conn=database1.Connection();
        var query = "select * from Employee where id=@id";
        var res = await conn.QuerySingleOrDefaultAsync<Employee>(query,new{id});
        return res!;
    }

    public async Task<List<Employee>> GetEmployees()
    {
        using var conn=database1.Connection();
        var query = await conn.QueryAsync<Employee>("select * d.Name,p.Title from Employee e join Department d on e.DepartmentId=d.id join Position p on e.PositionId=p.id");
        return query.ToList();
    }

    public async Task<bool> UpdateEmployee(int id, Employee employee)
    {
        using var conn = database1.Connection();
        var query = "update Employee set FirstName=@FirstName,LastName=@LastName,Email=@Email,Phone=@Phone,HireDate=@HireDate,Salary=@Salary,IsActive=@IsActive,DepartmentId=@DepartmentId,PositionId=@PositionId where id=@id";
        var res = await conn.ExecuteAsync(query,new {id,employee.FirstName,employee.LastName,employee.Email,employee.Phone,employee.HireDate,employee.Salary,employee.IsActive,employee.DepartmentId,employee.PositionId});
        return res>0;
    }

}
