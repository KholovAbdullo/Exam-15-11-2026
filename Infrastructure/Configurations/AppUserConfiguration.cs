using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class AppUserConfiguration:IEntityTypeConfiguration<AppUsers>
{
    public void Configure (EntityTypeBuilder<AppUsers> builder)
    {
        builder.HasIndex(x=>x.Username).IsUnique();
    }
}
