namespace Fictora.Api.Data;
using Microsoft.EntityFrameworkCore;
using Entity;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
    {
                
    }
    
    public DbSet<UserCompleted>  UserCompleted { get; set; }
}