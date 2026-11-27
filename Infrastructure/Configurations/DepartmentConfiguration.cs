using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data;

public class DepartmentConfiguration:IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments");  
        builder.HasKey(x=>x.id);
        builder.Property(x=>x.id).ValueGeneratedOnAdd();
        builder.Property(x=>x.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(x=>x.Name).IsUnique();
        builder.Property(x=>x.Description).HasMaxLength(500).IsRequired(false);
        builder.Property(x=>x.CreatedAt).HasDefaultValueSql("timezone('utc', now())");
        builder.HasMany(x=>x.Employees).WithOne(x=>x.Department).HasForeignKey(x=>x.DepartmentId);
    }
}
