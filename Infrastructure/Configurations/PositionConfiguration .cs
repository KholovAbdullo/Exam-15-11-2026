using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("Positions");
        builder.HasKey(x=>x.id);
        builder.Property(x=>x.id).ValueGeneratedOnAdd();
        builder.Property(x=>x.Title).IsRequired().HasMaxLength(100);
        builder.HasIndex(x=>x.Title).IsUnique();
        builder.Property(x=>x.MaxSalary).HasPrecision(18,2);
        builder.Property(x=>x.MinSalary).HasPrecision(18,2);
    }
}
