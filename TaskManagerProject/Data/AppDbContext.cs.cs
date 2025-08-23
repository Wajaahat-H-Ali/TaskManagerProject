


using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TaskManagerProject.Models;

namespace TaskManagerProject.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AppDbContext> Tasks { get; set; }


    }

}
