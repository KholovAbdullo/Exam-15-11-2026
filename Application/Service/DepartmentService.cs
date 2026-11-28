using System.Net;
using Application.DTOs.Department;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Service;

public class DepartmentService(IDepartmentRepository departmentRepository):IDepartmentService
{
    private IDepartmentRepository departmente = departmentRepository;

    public async Task<ApiResponse<bool>> AddDepartment(CreateDepartmentDto department)
    {
        var departments = new Department()
        {
            Name = department.Name,
            Description=department.Description,
        };

        var res = await departmente.AddDepartment(departments);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Added!",res);
    }

    public async Task<ApiResponse<bool>> DeleteDepartment(int id)
    {
        var res = await departmente.DeleteDepartment(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Delete!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Delete!",res);
    }

    public async Task<ApiResponse<DepartmentDto>> GetDepartment(int id)
    {
        var res = await departmente.GetDepartment(id);
        if (res == null)
        {
            return new ApiResponse<DepartmentDto>(HttpStatusCode.NotFound, "Department not found!",null!);
        }

        var depart = new DepartmentDto()
        {
            Id=res.id,
            Name=res.Name,
            Description=res.Description,
            CreatedAt=res.CreatedAt   
        };

        return new ApiResponse<DepartmentDto>(HttpStatusCode.OK, "Department!",depart);
    }

    public async Task<PagedResponse<List<DepartmentDto>>> GetDepartments(DepartmentFilter? filter)
{
    filter ??= new DepartmentFilter();
    filter.Page = Math.Max(1, filter.Page);
    filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
    var (department, totalRecords) = await departmente.GetDepartments(filter);
    var depart = department.Select(d => new DepartmentDto
    {
        Id = d.id,
        Name = d.Name,
        Description = d.Description,
        CreatedAt = d.CreatedAt
    }).ToList();

    var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
    return new PagedResponse<List<DepartmentDto>>(HttpStatusCode.OK,"List Departments!",depart,totalRecords,filter.Page,filter.PageSize,totalPages);
}

    public async Task<ApiResponse<bool>> UpdateDepartment(int id, UpdateDepartmentDto department)
    {
        var departments = new Department()
        {
            Name = department.Name,
            Description=department.Description,
        };

        var res = await departmente.UpdateDepartment(id,departments);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Update!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Update!",res);
    }
}
