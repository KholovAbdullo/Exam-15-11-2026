using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class EmployeeRepository(Database database):IEmployeeRepository
{
    private Database database1 = database;

    public async Task<bool> AddEmployee(Employee employee)
    {
        database1.Employees.Add(employee);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteEmployee(int id)
    {
        var res = await database1.Employees.FirstOrDefaultAsync(x=>x.id==id);
        if (res != null)
        {
            database1.Employees.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<bool> EmployeePatch(int id)
    {
        var res = await database1.Employees.FirstOrDefaultAsync(x=>x.id==id);
        if (res != null)
        {
            res.IsActive=false;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<Employee> GetEmployee(int id)
    {
        var res = await database1.Employees.Include(x=>x.Department).Include(x=>x.Position).FirstOrDefaultAsync(x=>x.id==id);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<Employee> GetEmployeeAsync(int id)
    {
        var res = await database1.Employees.Include(x=>x.Department).Include(x=>x.Position).FirstOrDefaultAsync(x=>x.id==id);
        return res!;
    }

    public async Task<List<Employee>> GetEmployees()
    {
        return await database1.Employees.Include(x=>x.Department).Include(x=>x.Position).ToListAsync();
    }

    public async Task<List<Employee>> GetEmployeesAsync()
    {
        return await database1.Employees.Include(x=>x.Department).Include(x=>x.Position).ToListAsync();
    }

    public async Task<bool> UpdateEmployee(int id, Employee employee)
    {
        var res = await database1.Employees.FirstOrDefaultAsync(x=>x.id==id);
        if (res != null)
        {
            res.FirstName=employee.FirstName;
            res.LastName=employee.LastName;
            res.Email=employee.Email;
            res.Phone=employee.Phone;
            res.HireDate=employee.HireDate;
            res.Salary=employee.Salary;
            res.IsActive=employee.IsActive;
            res.DepartmentId=employee.DepartmentId;
            res.PositionId=employee.PositionId;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

}
