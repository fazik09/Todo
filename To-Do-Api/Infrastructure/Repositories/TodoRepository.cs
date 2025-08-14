using System.Security.Claims;
using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using To_Do_Api.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace To_Do_Api.Infrastructure.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly TodoDbContext _context;

    public TodoRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<TodoItem> GetByIdAsync(int id, ClaimsPrincipal user)
    {
        var todo = await _context.TodoItems.FindAsync(id);
        if ( todo is not null )
        {
            if ( todo.Id != int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty) )
            {
                todo = null;
            }
        }

        return todo;

    }
    public async Task<List<TodoItem>> GetAllAsync(ClaimsPrincipal user)
    {
        int userId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty);
        return await _context.TodoItems
            .Where(t => t.UserId == userId)
            .ToListAsync();
    }

    public async Task AddAsync(TodoItem item, ClaimsPrincipal user)
    {
        int userId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty);
        item.UserId = userId;
        await _context.TodoItems.AddAsync(item);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TodoItem item)
    {
        _context.TodoItems.Update(item);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.TodoItems.FindAsync(id);
        if (item != null)
        {
            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}