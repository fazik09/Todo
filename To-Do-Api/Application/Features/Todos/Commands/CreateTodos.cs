using System.Security.Claims;
using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using To_Do_Api.Presentation.RequestModels;
using MediatR;

namespace To_Do_Api.Application.Commands;

public record CreateTodoCommand(TodoItemRequest Item, ClaimsPrincipal user) : IRequest<int>;

public class CreateTodoHandler : IRequestHandler<CreateTodoCommand, int>
{
    
    private readonly ITodoRepository _repo;

    public CreateTodoHandler(ITodoRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        var item = new TodoItem
        {
            Title = request.Item.Title,
            Description = request.Item.Description,
            isCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(item, request.user);
        return item.Id;
    }
}
