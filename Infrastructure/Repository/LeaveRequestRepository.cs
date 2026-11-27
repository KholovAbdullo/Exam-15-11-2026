using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class LeaveRequestRepository(Database database):ILeaveRequestRepository
{
    private Database database1 = database;

    public async Task<bool> AddLeaveRequest(LeaveRequest leaveRequest)
    {
        database1.LeaveRequests.Add(leaveRequest);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteLeaveRequest(int id)
    {
        var res = await database1.LeaveRequests.FirstOrDefaultAsync(x=>x.id==id);
        if (res != null)
        {
            database1.LeaveRequests.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<LeaveRequest> GetLeaveRequest(int id)
    {
        var res = await database1.LeaveRequests.FirstOrDefaultAsync(x=>x.id==id);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<LeaveRequest> GetLeaveRequestAsync(int id)
    {
        var res = await database1.LeaveRequests.Include(x=>x.Employee).FirstOrDefaultAsync(x=>x.id==id);
        if (res == null)
        {
            return null!;
        }
        return res;
    }


    public async Task<List<LeaveRequest>> GetLeaveRequests(LeaveRequestFilter filter)
    {
        var res = database1.LeaveRequests.Include(x=>x.Employee).AsQueryable();
        if (filter.EmployeeId.HasValue)
        {
            res=res.Where(x=>x.EmployeeId==filter.EmployeeId);
        }

        if (filter.LeaveType.HasValue)
        {
            res=res.Where(x=>x.LeaveType==filter.LeaveType);
        }

        if (filter.Status.HasValue)
        {
            res=res.Where(x=>x.Status==filter.Status);
        }

        if (filter.StartDate.HasValue)
        {
            res=res.Where(x=>x.StartDate>=filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            res=res.Where(x=>x.EndDate<=filter.EndDate.Value);
        }
        return await res.ToListAsync();
    }

    public async Task<List<LeaveRequest>> GetLeaveRequestsAsync()
    {
        return await database1.LeaveRequests.Include(x=>x.Employee).ToListAsync();
    }

    public async Task<bool> UpdateLeaveRequest(int id, LeaveRequest leaveRequest)
    {
        var res = await database1.LeaveRequests.FirstOrDefaultAsync(x=>x.id==id);
        if (res != null)
        {
            res.EmployeeId=leaveRequest.EmployeeId;
            res.LeaveType=leaveRequest.LeaveType;
            res.StartDate=leaveRequest.StartDate;
            res.EndDate=leaveRequest.EndDate;
            res.Status=leaveRequest.Status;
            res.Reason=leaveRequest.Reason;
            res.CreatedAt=leaveRequest.CreatedAt;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

}
