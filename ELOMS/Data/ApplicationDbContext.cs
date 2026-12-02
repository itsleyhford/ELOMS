using ELOMS.Models;
using ELOMS.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Data;

/// <summary>
/// EF Core context. C# uses PascalCase, MySQL uses snake_case, so every table and column
/// is mapped here (Fluent API). Keep this file in sync with database/01_create_database.sql.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<User> Users => Set<User>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<OvertimeRequest> OvertimeRequests => Set<OvertimeRequest>();
    public DbSet<UndertimeRequest> UndertimeRequests => Set<UndertimeRequest>();
    public DbSet<RequestLog> RequestLogs => Set<RequestLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Department>(e =>
        {
            e.ToTable("departments");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(255);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(x => x.Name).IsUnique();
        });

        b.Entity<Employee>(e =>
        {
            e.ToTable("employees");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.EmployeeNo).HasColumnName("employee_no").HasMaxLength(20);
            e.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(50);
            e.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(50);
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(100);
            e.Property(x => x.ContactNo).HasColumnName("contact_no").HasMaxLength(20);
            e.Property(x => x.Position).HasColumnName("position").HasMaxLength(100);
            e.Property(x => x.EmploymentType).HasColumnName("employment_type").HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.DateHired).HasColumnName("date_hired").HasColumnType("date");
            e.Property(x => x.DepartmentId).HasColumnName("department_id");
            e.Property(x => x.ManagerId).HasColumnName("manager_id");
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(x => x.EmployeeNo).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasOne(x => x.Department).WithMany(d => d.Employees)
                .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Manager).WithMany()
                .HasForeignKey(x => x.ManagerId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<User>(e =>
        {
            e.ToTable("users");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Username).HasColumnName("username").HasMaxLength(50);
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(255);
            e.Property(x => x.Role).HasColumnName("role").HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.EmployeeId).HasColumnName("employee_id");
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.LastLoginAt).HasColumnName("last_login_at");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.EmployeeId).IsUnique();
            e.HasOne(x => x.Employee).WithOne(emp => emp.User)
                .HasForeignKey<User>(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<LeaveType>(e =>
        {
            e.ToTable("leave_types");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(50);
            e.Property(x => x.DefaultDaysPerYear).HasColumnName("default_days_per_year").HasPrecision(5, 1);
            e.Property(x => x.IsPaid).HasColumnName("is_paid");
            e.Property(x => x.RequiresAttachment).HasColumnName("requires_attachment");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(x => x.Name).IsUnique();
            e.Ignore(x => x.IsSickLeave);
        });

        b.Entity<LeaveBalance>(e =>
        {
            e.ToTable("leave_balances");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.EmployeeId).HasColumnName("employee_id");
            e.Property(x => x.LeaveTypeId).HasColumnName("leave_type_id");
            e.Property(x => x.Year).HasColumnName("year");
            e.Property(x => x.AllocatedDays).HasColumnName("allocated_days").HasPrecision(5, 1);
            e.Property(x => x.UsedDays).HasColumnName("used_days").HasPrecision(5, 1);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(x => new { x.EmployeeId, x.LeaveTypeId, x.Year }).IsUnique();
            e.HasOne(x => x.Employee).WithMany(emp => emp.LeaveBalances)
                .HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.LeaveType).WithMany()
                .HasForeignKey(x => x.LeaveTypeId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<LeaveRequest>(e =>
        {
            e.ToTable("leave_requests");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.EmployeeId).HasColumnName("employee_id");
            e.Property(x => x.LeaveTypeId).HasColumnName("leave_type_id");
            e.Property(x => x.StartDate).HasColumnName("start_date").HasColumnType("date");
            e.Property(x => x.EndDate).HasColumnName("end_date").HasColumnType("date");
            e.Property(x => x.TotalDays).HasColumnName("total_days").HasPrecision(5, 1);
            e.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(500);
            MapProcessing(e);
            e.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.LeaveType).WithMany().HasForeignKey(x => x.LeaveTypeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ProcessedBy).WithMany().HasForeignKey(x => x.ProcessedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.Status);
        });

        b.Entity<OvertimeRequest>(e =>
        {
            e.ToTable("overtime_requests");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.EmployeeId).HasColumnName("employee_id");
            e.Property(x => x.OtDate).HasColumnName("ot_date").HasColumnType("date");
            e.Property(x => x.StartTime).HasColumnName("start_time").HasColumnType("time");
            e.Property(x => x.EndTime).HasColumnName("end_time").HasColumnType("time");
            e.Property(x => x.Hours).HasColumnName("hours").HasPrecision(4, 1);
            e.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(500);
            MapProcessing(e);
            e.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ProcessedBy).WithMany().HasForeignKey(x => x.ProcessedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.Status);
        });

        b.Entity<UndertimeRequest>(e =>
        {
            e.ToTable("undertime_requests");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.EmployeeId).HasColumnName("employee_id");
            e.Property(x => x.UtDate).HasColumnName("ut_date").HasColumnType("date");
            e.Property(x => x.RequestedTimeOut).HasColumnName("requested_time_out").HasColumnType("time");
            e.Property(x => x.Hours).HasColumnName("hours").HasPrecision(4, 2);
            e.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(500);
            MapProcessing(e);
            e.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ProcessedBy).WithMany().HasForeignKey(x => x.ProcessedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.Status);
        });

        b.Entity<RequestLog>(e =>
        {
            e.ToTable("request_logs");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.RequestKind).HasColumnName("request_kind").HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.RequestId).HasColumnName("request_id");
            e.Property(x => x.Action).HasColumnName("action").HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.FromStatus).HasColumnName("from_status").HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.ToStatus).HasColumnName("to_status").HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.ActedByUserId).HasColumnName("acted_by_user_id");
            e.Property(x => x.Remarks).HasColumnName("remarks").HasMaxLength(500);
            e.Property(x => x.ActedAt).HasColumnName("acted_at");
            e.HasIndex(x => new { x.RequestKind, x.RequestId });
            e.HasOne(x => x.ActedBy).WithMany().HasForeignKey(x => x.ActedByUserId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    /// <summary>Columns shared by the three request tables (status and approval info).</summary>
    private static void MapProcessing<T>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> e)
        where T : class, IApprovableRequest
    {
        // String names are used because T is generic (the same mapping is reused for 3 tables).
        e.Property<RequestStatus>("Status").HasColumnName("status").HasConversion<string>().HasMaxLength(20);
        e.Property<int?>("ProcessedByUserId").HasColumnName("processed_by_user_id");
        e.Property<DateTime?>("ProcessedAt").HasColumnName("processed_at");
        e.Property<string?>("Remarks").HasColumnName("remarks").HasMaxLength(500);
        e.Property<DateTime>("CreatedAt").HasColumnName("created_at");
        e.Property<DateTime>("UpdatedAt").HasColumnName("updated_at");
        e.Ignore("Kind");
    }
}
