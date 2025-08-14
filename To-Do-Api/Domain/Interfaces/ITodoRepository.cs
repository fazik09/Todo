using System.Security.Claims;
using To_Do_Api.Domain.Entities;

namespace To_Do_Api.Domain.Interfaces;

public interface ITodoRepository
{
    Task<TodoItem> GetByIdAsync(int id, ClaimsPrincipal user);
    Task<List<TodoItem>> GetAllAsync(ClaimsPrincipal user);
    Task AddAsync(TodoItem item, ClaimsPrincipal user);
    Task UpdateAsync(TodoItem item);
    Task DeleteAsync(int id);
}