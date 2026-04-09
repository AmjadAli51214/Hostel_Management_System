using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) 
        {
            
        }

        public DbSet<Room> Rooms { get; set; }//table represent
        public DbSet<Student> Students { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }
}