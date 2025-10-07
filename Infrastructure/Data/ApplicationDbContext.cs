using ClearerAuthSytem.Core.Entities;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    internal async Task SaveChangesAsync()
    {
        await base.SaveChangesAsync();
    }
}
