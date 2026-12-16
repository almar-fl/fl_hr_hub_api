using HRHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRHub.Infrastructure.Data.Configurations;

public class EmployeeCompanyConfiguration : IEntityTypeConfiguration<EmployeeCompany>
{
    public void Configure(EntityTypeBuilder<EmployeeCompany> builder)
    {
        builder.ToTable("EmployeeCompanies");

        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.EmployeeId).IsUnique();

        builder.HasOne(x => x.Company)
            .WithMany(c => c.EmployeeCompanies)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Department)
            .WithMany(d => d.EmployeeCompanies)
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Position)
            .WithMany(p => p.EmployeeCompanies)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Self-referencing FK: the employee's immediate head. Restrict delete to avoid
        // multiple cascade paths back to Employee (EF/SQL Server would reject cascade here anyway).
        builder.HasOne(x => x.AssignedToEmployee)
            .WithMany(e => e.DirectReports)
            .HasForeignKey(x => x.AssignedTo)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
