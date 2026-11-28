using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<bool> AddEmployee(Employee employee);
    Task<bool> UpdateEmployee(int id,Employee employee);
    Task<bool> DeleteEmployee(int id);
    Task<Employee> GetEmployee(int id);
    Task<(List<Employee> employees, int TotalCount)> GetEmployees(EmployeeFilter filter);
    Task<bool> EmployeePatch(int id);
    Task<Employee> GetEmployeeAsync(int id);
    Task<List<Employee>> GetEmployeesAsync();
}
