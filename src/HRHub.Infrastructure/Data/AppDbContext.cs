using HRHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRHub.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeePersonal> EmployeePersonals => Set<EmployeePersonal>();
    public DbSet<EmployeeGovernment> EmployeeGovernments => Set<EmployeeGovernment>();
    public DbSet<EmployeeCompany> EmployeeCompanies => Set<EmployeeCompany>();

    public DbSet<Title> Titles => Set<Title>();
    public DbSet<Suffix> Suffixes => Set<Suffix>();
    public DbSet<Gender> Genders => Set<Gender>();
    public DbSet<MaritalStatus> MaritalStatuses => Set<MaritalStatus>();
    public DbSet<Status> Statuses => Set<Status>();

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Position> Positions => Set<Position>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
