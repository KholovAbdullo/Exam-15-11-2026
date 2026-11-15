using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repository;

public class LeaveRequestRepository(Database database):ILeaveRequestRepository
{
    private Database database1 = database;

    public async Task<bool> AddLeaveRequest(LeaveRequest leaveRequest)
    {
        using var conn=database1.Connection();
        var query = "insert into LeaveRequest(EmployeeId,LeaveType,StartDate,EndDate,Status,Reason,CreatedAt) values(@EmployeeId,@LeaveType,@StartDate,@EndDate,@Status,@Reason,@CreatedAt)";
        var res = await conn.ExecuteAsync(query,leaveRequest);
        return res>0;
    }

    public async Task<bool> DeleteLeaveRequest(int id)
    {
        using var conn=database1.Connection();
        var query = "delete from LeaveRequest where id=@id";
        var res = await conn.ExecuteAsync(query,new {id});
        return res>0;
    }

    public async Task<LeaveRequest> GetLeaveRequest(int id)
    {
        using var conn=database1.Connection();
        var query = "select * from LeaveRequest where id=@id";
        var res = await conn.QuerySingleOrDefaultAsync<LeaveRequest>(query,new{id});
        return res!;
    }

    public async Task<List<LeaveRequest>> GetLeaveRequests()
    {
        using var conn=database1.Connection();
        var query = await conn.QueryAsync<LeaveRequest>("select * from LeaveRequest");
        return query.ToList();
    }

    public async Task<bool> UpdateLeaveRequest(int id, LeaveRequest leaveRequest)
    {
        using var conn=database1.Connection();
        var query = "update LeaveRequest set EmployeeId=@EmployeeId,LeaveType=@LeaveType,StartDate=@StartDate,EndDate=@EndDate,Status=@Status,Reason=@Reason,CreatedAt=@CreatedAt where id=@id";
        var res = await conn.ExecuteAsync(query,new {id,leaveRequest.EmployeeId,leaveRequest.LeaveType,leaveRequest.StartDate,leaveRequest.EndDate,leaveRequest.Status,leaveRequest.Reason,leaveRequest.CreatedAt});
        return res>0;
    }
}
