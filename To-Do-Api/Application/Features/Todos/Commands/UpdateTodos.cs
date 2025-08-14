using System.Security.Claims;
using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using MediatR;

namespace To_Do_Api.Application.Commands;

public record UpdateTodoCommand(int Id, string Title, string Description, bool IsCompleted, ClaimsPrincipal user) : IRequest<IResult>;

public class UpdateTodoHandler : IRequestHandler<UpdateTodoCommand, IResult>
{
    private readonly ITodoRepository _repo;

    public UpdateTodoHandler(ITodoRepository repo)
    {
        _repo = repo;
    }

    public async Task<IResult> Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
    {
        var item = await _repo.GetByIdAsync(request.Id, request.user);
        if (item == null) return Results.NotFound();

        item.Title = request.Title;
        item.Description = request.Description;
        item.isCompleted = request.IsCompleted;

        await _repo.UpdateAsync(item);
        return Results.Ok();
    }
}
