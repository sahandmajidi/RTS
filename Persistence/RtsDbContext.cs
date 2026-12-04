using Microsoft.EntityFrameworkCore;
using Persistence.Common;

namespace Persistence;

/// <summary>
/// Application database context for RTS.
/// Common security and user tables are inherited from <see cref="CommonDbContext"/>.
/// Domain-specific DbSets can be added here as the platform modules are introduced.
/// </summary>
public sealed class RtsDbContext(DbContextOptions<RtsDbContext> options) : CommonDbContext(options);
