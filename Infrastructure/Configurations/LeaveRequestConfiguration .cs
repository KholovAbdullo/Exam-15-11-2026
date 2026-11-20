using Domain.Enums;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.ToTable("LeaveRequests");
        builder.HasKey(x=>x.id);
        builder.Property(x=>x.id).ValueGeneratedOnAdd();
        builder.Property(x=>x.LeaveType).IsRequired();
        builder.Property(x=>x.Status).IsRequired().HasDefaultValue(LeaveStatus.Pending);
        builder.Property(x=>x.Reason).HasMaxLength(500).IsRequired(false);
    }
}
