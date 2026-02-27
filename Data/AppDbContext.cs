using Microsoft.EntityFrameworkCore;
using BizSecureDemo22180072.Models;

namespace BizSecureDemo22180072.Data;

public class AppDbContext : DbContext
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Order> Orders => Set<Order>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
