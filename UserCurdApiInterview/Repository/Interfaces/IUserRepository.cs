using UserCurdApiInterview.Model;

namespace UserCurdApiInterview.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAlluserAsync();
        Task<User?> GetUserById(int id);
        Task<User> AddUserAsync (User user); 
        Task<User?> UpdateUserAsync (User user);
        Task <bool> DeleteUserAsync (int id);

    }
}
