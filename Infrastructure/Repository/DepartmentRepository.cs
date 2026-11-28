using Dapper;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class DepartmentRepository(Database database):IDepartmentRepository
{
    private Database database1 = database;

    public async Task<bool> AddDepartment(Department department)
    {
        database1.Departments.Add(department);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteDepartment(int id)
    {
        var res = await database1.Departments.FirstOrDefaultAsync(x=>x.id==id);
        if (res != null)
        {
            database1.Departments.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<Department> GetDepartment(int id)
    {
        var res = await database1.Departments.FirstOrDefaultAsync(x=>x.id==id);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<(List<Department> departments, int TotalCount)> GetDepartments(DepartmentFilter filter)
    {
        IQueryable<Department> department = database1.Departments.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            department = department.Where(x=>x.Name.ToLower().Contains(filter.Name.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Description))
        {
            department = department.Where(x=>x.Description!.Contains(filter.Description));
        }

        var totalRecords = await department.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Department>(), totalRecords);
        }

        var pageEmployees = await department
            .OrderBy(x => x.id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageEmployees, totalRecords);
    }

    public async Task<bool> UpdateDepartment(int id, Department department)
    {
        var res = await database1.Departments.FirstOrDefaultAsync(x=>x.id==id);
        if (res != null)
        {
            res.Name=department.Name;
            res.Description=department.Description;
            res.CreatedAt=department.CreatedAt;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }
}
