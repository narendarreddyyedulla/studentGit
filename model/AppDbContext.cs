
using Microsoft.EntityFrameworkCore;
namespace studentGitApi.Controllers.model

{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options) : base(options) { }
       public DbSet<Student> students { get; set; }
    }
}
