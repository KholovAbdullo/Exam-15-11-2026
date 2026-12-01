using Application.DTOs.Department;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DepartmentController(IDepartmentService departmentService,ILogger<DepartmentController> logger) : ControllerBase
{
    private IDepartmentService service = departmentService;

    private ILogger<DepartmentController> loggerservic = logger;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddDepartment(CreateDepartmentDto department)
    {
        loggerservic.LogInformation("Added new Department!");
        return await service.AddDepartment(department);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateDepartment(int id,UpdateDepartmentDto department)
    {
        loggerservic.LogInformation("Update Department id:{id}",id);
        return await service.UpdateDepartment(id,department);
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeleteDepartment(int id)
    {
        loggerservic.LogInformation("Delete Department id{id}",id);
        return await service.DeleteDepartment(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<DepartmentDto>> GetDepartment(int id)
    {
        loggerservic.LogInformation("Get Department id{id}",id);
        return await service.GetDepartment(id);
    }

    [HttpGet]
    public async Task<ApiResponse<List<DepartmentDto>>> GetDepartments([FromQuery]DepartmentFilter filter)
    {
        loggerservic.LogInformation("Get All Department!");
        return await service.GetDepartments(filter);
    }
}
