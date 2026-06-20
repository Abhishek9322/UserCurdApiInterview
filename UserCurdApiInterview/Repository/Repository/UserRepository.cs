using Microsoft.EntityFrameworkCore;
using System.Collections.Immutable;
using UserCurdApiInterview.Data;
using UserCurdApiInterview.Model;
using UserCurdApiInterview.Repository.Interfaces;

namespace UserCurdApiInterview.Repository.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDbContext _context;
        public UserRepository(UserDbContext context)
        {
            _context = context;   
        }

        public async Task<List<User>> GetAlluserAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(users => users.Id==id);
        }

        public async Task<User> AddUserAsync(User user)
        {
           await _context.Users.AddAsync(user);

            await _context.SaveChangesAsync();
            return user;
        }

       
        public async Task<User?> UpdateUserAsync(User user)
        {
          var exitstingUser=await _context.Users.FindAsync(user.Id);

            if (exitstingUser == null)
                return null;

            exitstingUser.Name= user.Name;
            exitstingUser.Email= user.Email;
            exitstingUser.Salary= user.Salary;

           await  _context.SaveChangesAsync();
            return exitstingUser;

        }
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if(user == null)
                return false;

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();  

            return true;

        }
    }
}
