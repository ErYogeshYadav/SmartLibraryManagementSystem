using LMS_Domain.Entities;

namespace LMS_Domain.Interfaces;

/// <summary>
/// Unit of Work pattern interface
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<Institution> Institutions { get; }
    IRepository<Branch> Branches { get; }
    IRepository<Library> Libraries { get; }
    IRepository<User> Users { get; }
    IRepository<Role> Roles { get; }
    IRepository<UserRole> UserRoles { get; }
    IRepository<Permission> Permissions { get; }
    IRepository<RolePermission> RolePermissions { get; }
    IRepository<Student> Students { get; }
    IRepository<Seat> Seats { get; }
    IRepository<Subscription> Subscriptions { get; }
    IRepository<Payment> Payments { get; }
    IRepository<Attendance> Attendances { get; }
    IRepository<Notification> Notifications { get; }
    IRepository<Book> Books { get; }
    IRepository<ActivityLog> ActivityLogs { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
