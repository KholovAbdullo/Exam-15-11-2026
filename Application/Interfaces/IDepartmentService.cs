using Application.DTOs.Department;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface IDepartmentService
{
    Task<ApiResponse<bool>> AddDepartment(CreateDepartmentDto department);
    Task<ApiResponse<bool>> UpdateDepartment(int id,UpdateDepartmentDto department);
    Task<ApiResponse<bool>> DeleteDepartment(int id);
    Task<ApiResponse<DepartmentDto>> GetDepartment(int id);
    Task<PagedResponse<List<DepartmentDto>>> GetDepartments(DepartmentFilter? filter);
}
