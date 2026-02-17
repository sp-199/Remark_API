using Microsoft.EntityFrameworkCore;
using Remark_API.Models;

namespace Remark_API.Data;

public class RemarkDbContext : DbContext
{
    public RemarkDbContext(DbContextOptions<RemarkDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Booking> Bookings => Set<Booking>();
}
