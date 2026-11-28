using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IDepartmentRepository
{
    Task<bool> AddDepartment(Department department);
    Task<bool> UpdateDepartment(int id,Department department);
    Task<bool> DeleteDepartment(int id);
    Task<Department> GetDepartment(int id);
    Task<(List<Department> departments, int TotalCount)> GetDepartments(DepartmentFilter filter);
}
