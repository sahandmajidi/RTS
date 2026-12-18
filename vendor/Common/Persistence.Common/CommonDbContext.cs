using Entities.Common;
using Entities.Common.Authorization;
using Entities.Common.Security;
using Entities.Common.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Services.Common;

namespace Persistence.Common;

public abstract class CommonDbContext(DbContextOptions options) : DbContext(options), IDb
{
    private readonly IList<Action> _postSaveActions = new List<Action>();

    public DbSet<AppSession> AppSessions { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<LoginAttempt> LoginAttempts { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<Permission> Permissions { get; set; } = null!;
    public DbSet<RolePermission> RolePermissions { get; set; } = null!;
    public DbSet<UserRole> UserRoles { get; set; } = null!;
    public DbSet<MenuItem> MenuItems { get; set; } = null!;
    public DbSet<MenuItemPermission> MenuItemPermissions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CommonDbContext).Assembly);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var foreignKey in entity.GetForeignKeys())
                foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
        }

        base.OnModelCreating(modelBuilder);
    }

    public virtual bool AutoDetectChanges
    {
        get => ChangeTracker.AutoDetectChangesEnabled;
        set => ChangeTracker.AutoDetectChangesEnabled = value;
    }

    public int? CommandTimeout
    {
        set => Database.SetCommandTimeout(value);
    }

    public void AddPostSaveAction(Action action) => _postSaveActions.Add(action);

    public IQueryable<TEntity> Query<TEntity>() where TEntity : class, IEntity
    {
        return Set<TEntity>().AsNoTracking().OrderByDescending(entity => entity.Id);
    }

    void IDb.Add<TEntity>(TEntity entity) => base.Add(entity);

    void IDb.Update<TEntity>(TEntity entity) => base.Update(entity);

    void IDb.Remove<TEntity>(TEntity entity) => base.Remove(entity);

    public void Save() => SaveChanges();

    public Task<int> SaveAsync() => SaveChangesAsync();

    public Task<IDbContextTransaction> BeginTransactionAsync() => Database.BeginTransactionAsync();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        var result = base.SaveChanges(acceptAllChangesOnSuccess);
        ExecutePostSaveActions();
        return result;
    }

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        ExecutePostSaveActions();
        return result;
    }

    private void ExecutePostSaveActions()
    {
        foreach (var action in _postSaveActions)
            action.Invoke();

        _postSaveActions.Clear();
    }
}
