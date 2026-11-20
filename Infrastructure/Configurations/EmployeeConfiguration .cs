using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");
        builder.HasKey(x=>x.id);
        builder.Property(x=>x.id).ValueGeneratedOnAdd();
        builder.Property(x=>x.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(x=>x.LastName).IsRequired().HasMaxLength(100);
        builder.Property(x=>x.Email).IsRequired();
        builder.HasIndex(x=>x.Email).IsUnique();
        builder.Property(x=>x.Phone).HasMaxLength(30).IsRequired(false);
        builder.Property(x=>x.Salary).HasPrecision(18,2);
        builder.Property(x=>x.IsActive).HasDefaultValue(true);
    }
}
