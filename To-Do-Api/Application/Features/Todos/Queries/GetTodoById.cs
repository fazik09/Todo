using System.Security.Claims;
using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using MediatR;

namespace To_Do_Api.Application.Queries;

public record GetTodoByIdQuery(int Id, ClaimsPrincipal user) : IRequest<TodoItem>;

public class GetTodoByIdHandler : IRequestHandler<GetTodoByIdQuery, TodoItem>
{
    private readonly ITodoRepository _repo;

    public GetTodoByIdHandler(ITodoRepository repo)
    {
        _repo = repo;
    }

    public async Task<TodoItem> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetByIdAsync(request.Id, request.user);
    }
}
