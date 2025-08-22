


using Microsoft.EntityFrameworkCore;
using TaskManagerProject.Models;

namespace TaskManagerProject.Data
{


    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<TaskItem> Tasks { get; set; }
    }






}