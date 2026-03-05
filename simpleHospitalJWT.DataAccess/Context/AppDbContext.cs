using Microsoft.EntityFrameworkCore;
using simpleHospitalJWT.DataAccess.Entities;

namespace simpleHospitalJWT.DataAccess.Context
{
    public class AppDbContext:DbContext
    {
        public DbSet<User > Users { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

     
    }
}
