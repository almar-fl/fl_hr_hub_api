using HRHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRHub.Infrastructure.Data.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ObjectId).IsRequired();
        builder.HasIndex(x => x.ObjectId).IsUnique();

        builder.Property(x => x.EmployeeId).IsRequired().HasMaxLength(50);
        builder.HasIndex(x => x.EmployeeId).IsUnique();

        builder.Property(x => x.LastName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.MiddleName).HasMaxLength(100);
        builder.Property(x => x.Nickname).HasMaxLength(100);

        builder.Property(x => x.CreatedBy).IsRequired().HasMaxLength(256);
        builder.Property(x => x.ModifiedBy).HasMaxLength(256);

        builder.HasOne(x => x.Title)
            .WithMany(t => t.Employees)
            .HasForeignKey(x => x.TitleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Suffix)
            .WithMany(s => s.Employees)
            .HasForeignKey(x => x.SuffixId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Status)
            .WithMany()
            .HasForeignKey(x => x.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        // 1:1 extensions - principal is Employee, dependents hold the FK + unique index.
        builder.HasOne(x => x.EmployeePersonal)
            .WithOne(p => p.Employee)
            .HasForeignKey<EmployeePersonal>(p => p.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.EmployeeGovernment)
            .WithOne(g => g.Employee)
            .HasForeignKey<EmployeeGovernment>(g => g.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.EmployeeCompany)
            .WithOne(c => c.Employee)
            .HasForeignKey<EmployeeCompany>(c => c.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
