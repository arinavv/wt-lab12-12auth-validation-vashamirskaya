using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_vashamirskaya.Models;

namespace wt_lab12_12auth_validation_vashamirskaya.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<BankAccount> Accounts => Set<BankAccount>();
    public DbSet<User> Users => Set<User>();
}