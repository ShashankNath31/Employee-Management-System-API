using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Data;

public sealed class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Leave> Leaves => Set<Leave>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<IdentityRole>().ToTable("Roles");
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");

        builder.Entity<Department>(entity =>
        {
            entity.HasIndex(department => department.Name).IsUnique();
            entity.Property(department => department.Name).IsRequired().HasMaxLength(120);
        });

        builder.Entity<Employee>(entity =>
        {
            entity.HasIndex(employee => employee.Email).IsUnique();
            entity.HasIndex(employee => employee.DepartmentId);
            entity.HasIndex(employee => employee.UserId).IsUnique();

            entity.Property(employee => employee.Email).IsRequired().HasMaxLength(160);
            entity.Property(employee => employee.FirstName).IsRequired().HasMaxLength(80);
            entity.Property(employee => employee.LastName).IsRequired().HasMaxLength(80);
            entity.Property(employee => employee.JobTitle).IsRequired().HasMaxLength(100);
            entity.Property(employee => employee.Salary).HasPrecision(12, 2);

            entity.HasOne(employee => employee.Department)
                .WithMany(department => department.Employees)
                .HasForeignKey(employee => employee.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(employee => employee.User)
                .WithOne(user => user.Employee)
                .HasForeignKey<Employee>(employee => employee.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Leave>(entity =>
        {
            entity.HasIndex(leave => leave.EmployeeId);
            entity.HasIndex(leave => leave.Status);
            entity.HasIndex(leave => new { leave.StartDate, leave.EndDate });

            entity.Property(leave => leave.Reason).IsRequired().HasMaxLength(500);
            entity.Property(leave => leave.Status).HasConversion<string>().HasMaxLength(30);
            entity.Property(leave => leave.LeaveType).HasConversion<string>().HasMaxLength(30);

            entity.HasOne(leave => leave.Employee)
                .WithMany(employee => employee.Leaves)
                .HasForeignKey(leave => leave.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Customer>(entity =>
        {
            entity.HasIndex(customer => customer.CustomerNumber).IsUnique();
            entity.HasIndex(customer => customer.Email).IsUnique();
            entity.HasIndex(customer => customer.KycStatus);
            entity.HasIndex(customer => customer.RiskCategory);

            entity.Property(customer => customer.CustomerNumber).IsRequired().HasMaxLength(24);
            entity.Property(customer => customer.FullName).IsRequired().HasMaxLength(140);
            entity.Property(customer => customer.Email).IsRequired().HasMaxLength(160);
            entity.Property(customer => customer.PhoneNumber).HasMaxLength(30);
            entity.Property(customer => customer.KycStatus).HasConversion<string>().HasMaxLength(30);
            entity.Property(customer => customer.RiskCategory).HasConversion<string>().HasMaxLength(30);
            entity.Property(customer => customer.AddressLine).HasMaxLength(240);
        });
    }
}
