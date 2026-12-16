using HRHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRHub.Infrastructure.Data.Configurations;

public class EmployeePersonalConfiguration : IEntityTypeConfiguration<EmployeePersonal>
{
    public void Configure(EntityTypeBuilder<EmployeePersonal> builder)
    {
        builder.ToTable("EmployeePersonals");

        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.EmployeeId).IsUnique();

        builder.Property(x => x.HomeAddress).HasMaxLength(500);
        builder.Property(x => x.OtherAddress).HasMaxLength(500);
        builder.Property(x => x.BusinessAddress).HasMaxLength(500);
        builder.Property(x => x.ProvincialAddress).HasMaxLength(500);
        builder.Property(x => x.EmailContact).HasMaxLength(256);
        builder.Property(x => x.MobileContact).HasMaxLength(50);
        builder.Property(x => x.TelephoneContact).HasMaxLength(50);
        builder.Property(x => x.BirthPlace).HasMaxLength(200);

        builder.HasOne(x => x.Gender)
            .WithMany(g => g.EmployeePersonals)
            .HasForeignKey(x => x.GenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MaritalStatus)
            .WithMany(m => m.EmployeePersonals)
            .HasForeignKey(x => x.MaritalStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
