using Application.DTOs.Employee;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EmployeeController(IEmployeeService employeeService, ILogger<EmployeeController> logger) : ControllerBase
{
    private IEmployeeService service = employeeService;
    private ILogger<EmployeeController> loggerservic = logger;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddEmployee(CreateEmployeeDto employee)
    {
        loggerservic.LogInformation("Added new Employee!");
        return await service.AddEmployee(employee);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateEmployee(int id,UpdateEmployeeDto employee)
    {
        loggerservic.LogInformation("Update Employee id:{id}",id);
        return await service.UpdateEmployee(id,employee);
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeleteEmployee(int id)
    {
        loggerservic.LogInformation("Delete Employee id{id}",id);
        return await service.DeleteEmployee(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<EmployeeDto>> GetEmployee(int id)
    {
        loggerservic.LogInformation("Get Employee id{id}",id);
        return await service.GetEmployee(id);
    }

    [HttpGet]
    public async Task<ApiResponse<List<EmployeeDto>>> GetEmployees([FromQuery]EmployeeFilter filter)
    {
        loggerservic.LogInformation("Get All Employees!");
        return await service.GetEmployees(filter);
    }

    [HttpPatch("{id:int}")]
    public async Task<ApiResponse<bool>> EmployeePatch(int id)
    {
        loggerservic.LogInformation("Patch Employee id{id}",id);
        return await service.EmployeePatch(id);
    }

    [HttpGet("async/{id:int}")]
    public async Task<ApiResponse<Employee>> GetEmployeeAsync(int id)
    {
        return await service.GetEmployeeAsync(id);
    }

    [HttpGet("async")]
    public async Task<ApiResponse<List<Employee>>> GetEmployeesAsync()
    {
        return await service.GetEmployeesAsync();
    }
}
