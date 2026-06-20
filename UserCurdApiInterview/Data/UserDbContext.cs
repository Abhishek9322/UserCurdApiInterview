using Microsoft.EntityFrameworkCore;
using UserCurdApiInterview.Model;

namespace UserCurdApiInterview.Data
{
    public class UserDbContext:DbContext
    {

        public UserDbContext(DbContextOptions<UserDbContext> options ):base(options)
        {
            
        }
        public DbSet<User> Users { get; set; }
        
    }
}
