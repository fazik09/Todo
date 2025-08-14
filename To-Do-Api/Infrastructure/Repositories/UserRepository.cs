using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using To_Do_Api.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace To_Do_Api.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly TodoDbContext _context;

    public UserRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<User> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        var item = await _context.Users.FindAsync(user.Id);
        if ( item != null )
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.Users.FindAsync(id);
        if (item != null)
        {
            _context.Users.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}