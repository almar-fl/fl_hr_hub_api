using HRHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRHub.Infrastructure.Data.Configurations;

public class EmployeeGovernmentConfiguration : IEntityTypeConfiguration<EmployeeGovernment>
{
    public void Configure(EntityTypeBuilder<EmployeeGovernment> builder)
    {
        builder.ToTable("EmployeeGovernments");

        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.EmployeeId).IsUnique();

        builder.Property(x => x.Tax).HasMaxLength(50);
        builder.Property(x => x.SSS).HasMaxLength(50);
        builder.Property(x => x.PagIbig).HasMaxLength(50);
        builder.Property(x => x.PhilHealth).HasMaxLength(50);
    }
}
