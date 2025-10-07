using ClearerAuthSytem.Core.Entities;

namespace ClearerAuthSytem.Core.Interface
{
	public interface IUserRepository
	{
        Task<User?> GetByUsernameAsync(string username);
        Task AddAsync(User user);
        Task UpdateAsync(User user, Guid Id);
    }
}
