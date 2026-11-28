using Application.DTOs.Employee;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface IEmployeeService
{
    Task<ApiResponse<bool>> AddEmployee(CreateEmployeeDto employee);
    Task<ApiResponse<bool>> UpdateEmployee(int id,UpdateEmployeeDto employee);
    Task<ApiResponse<bool>> DeleteEmployee(int id);
    Task<ApiResponse<EmployeeDto>> GetEmployee(int id);
    Task<PagedResponse<List<EmployeeDto>>> GetEmployees(EmployeeFilter? filter);
    Task<ApiResponse<bool>> EmployeePatch(int id);
    Task<ApiResponse<Employee>> GetEmployeeAsync(int id);
    Task<ApiResponse<List<Employee>>> GetEmployeesAsync();
}
