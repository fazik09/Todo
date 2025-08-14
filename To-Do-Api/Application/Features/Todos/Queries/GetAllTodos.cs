using System.Security.Claims;
using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using MediatR;

namespace To_Do_Api.Application.Queries;

public record GetAllTodosQuery(ClaimsPrincipal user) : IRequest<List<TodoItem>>;

public class GetAllTodosHandler : IRequestHandler<GetAllTodosQuery, List<TodoItem>>
{
    private readonly ITodoRepository _repo;

    public GetAllTodosHandler(ITodoRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<TodoItem>> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetAllAsync(request.user);
    }
}
