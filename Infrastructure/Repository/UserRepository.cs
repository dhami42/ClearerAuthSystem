using ClearerAuthSytem.Core.Entities;
using ClearerAuthSytem.Core.Interface;
using Microsoft.EntityFrameworkCore;

namespace ClearerAuthSystem.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _db;

    public UserRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
    }
    public async Task UpdateAsync(User user, Guid Id)
    {
        var userEntity = await _db.Users.FirstOrDefaultAsync(x => x.Id == Id);
        if (userEntity != null)
        {
            user.Email = userEntity.Email;
            _db.Users.Update(userEntity);
            await _db.SaveChangesAsync();
        }
    }
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

	Task<User> IUserRepository.GetByUsernameAsync(string username)
	{
	    var result = _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        return result;
	}
}
