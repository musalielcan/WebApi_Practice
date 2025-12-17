using Microsoft.EntityFrameworkCore;
using WebApiTEST.Entities;

namespace WebApiTEST.DAL.EFCore
{
    public class BackendDbContext:DbContext
    {
        public BackendDbContext(DbContextOptions<BackendDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
    }
}
