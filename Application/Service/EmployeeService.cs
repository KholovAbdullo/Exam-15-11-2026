using System.Net;
using Application.DTOs.Employee;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Service;

public class EmployeeService(IEmployeeRepository employeeRepository):IEmployeeService
{
    private IEmployeeRepository employe = employeeRepository;

    public async Task<ApiResponse<bool>> AddEmployee(CreateEmployeeDto employee)
    {
        var employees = new Employee()
        {
            FirstName=employee.FirstName,
            LastName=employee.LastName,
            Email=employee.Email,
            Phone=employee.Phone,
            HireDate=employee.HireDate,
            Salary=employee.Salary,
            DepartmentId=employee.DepartmentId,
            PositionId=employee.PositionId
        };

        var res = await employe.AddEmployee(employees);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Error Added!",res);
    }

    public async Task<ApiResponse<bool>> DeleteEmployee(int id)
    {
        var res = await employe.DeleteEmployee(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Delete!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Error Delete!",res);
    }

    public async Task<ApiResponse<bool>> EmployeePatch(int id)
    {
        var res = await employe.EmployeePatch(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Employee Patch!",res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound,"Employee not faund!",res);
    }

    public async Task<ApiResponse<EmployeeDto>> GetEmployee(int id)
    {
        var res = await employe.GetEmployee(id);
        if (res == null)
        {
            return new ApiResponse<EmployeeDto>(HttpStatusCode.NotFound, "GetEmployee not found!",null!);
        }

        var employee = new EmployeeDto()
        {
            id=res.id,
            FirstName=res.FirstName,
            LastName=res.LastName,
            Email=res.Email,
            Phone=res.Phone,
            HireDate=res.HireDate,
            Salary=res.Salary,
            IsActive=res.IsActive,
            DepartmentId=res.DepartmentId,
            PositionId=res.PositionId
        };

        return new ApiResponse<EmployeeDto>(HttpStatusCode.OK, "Employee!",employee);
    }

    public async Task<ApiResponse<Employee>> GetEmployeeAsync(int id)
    {
        var res = await employe.GetEmployeeAsync(id);
        if (res == null)
        {
            return new ApiResponse<Employee>(HttpStatusCode.NotFound, "Employee not found!",null!);
        }

        return new ApiResponse<Employee>(HttpStatusCode.OK, "Employee!",res);
    }


    public async Task<PagedResponse<List<EmployeeDto>>> GetEmployees(EmployeeFilter? filter)
    {

        filter ??=new EmployeeFilter();
        filter.Page=Math.Max(1,filter.Page);
        filter.PageSize=Math.Clamp(filter.PageSize,1,100);

        var (employees, totalcount) = await employe.GetEmployees(filter);
        var totalPages = (int)Math.Ceiling(totalcount / (double)filter.PageSize);
        var result = employees.Select(e => new EmployeeDto
        {
            id = e.id,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Email = e.Email,
            Phone = e.Phone,
            HireDate = e.HireDate,
            Salary = e.Salary,
            IsActive = e.IsActive,
            DepartmentId = e.DepartmentId,
            PositionId = e.PositionId
        }).ToList();
        return new PagedResponse<List<EmployeeDto>>(HttpStatusCode.OK,"Employees!",result,totalcount,filter.Page,filter.PageSize,totalPages);
    }

    public async Task<ApiResponse<List<Employee>>> GetEmployeesAsync()
    {
        var res = await employe.GetEmployeesAsync();
        return new ApiResponse<List<Employee>>(HttpStatusCode.OK, "Employees!",res);
    }


    public async Task<ApiResponse<bool>> UpdateEmployee(int id, UpdateEmployeeDto employee)
    {
         var employees = new Employee()
        {
            FirstName=employee.FirstName,
            LastName=employee.LastName,
            Email=employee.Email,
            Phone=employee.Phone,
            HireDate=employee.HireDate,
            Salary=employee.Salary,
            DepartmentId=employee.DepartmentId,
            PositionId=employee.PositionId
        };

        var res = await employe.UpdateEmployee(id,employees);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Update!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Error Update!",res);
    }

}
