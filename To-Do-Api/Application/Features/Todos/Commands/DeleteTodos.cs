using System.Security.Claims;
using To_Do_Api.Domain.Interfaces;
using To_Do_Api.Domain.Interfaces;
using MediatR;

namespace To_Do_Api.Application.Commands;

public record DeleteTodoCommand(int Id, ClaimsPrincipal user) : IRequest <IResult>;

public class DeleteTodoHandler : IRequestHandler<DeleteTodoCommand, IResult>
{
    private readonly ITodoRepository _repo;

    public DeleteTodoHandler(ITodoRepository repo)
    {
        _repo = repo;
    }

    public async Task<IResult> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
    {
        if ( request.Id > 0 )
        {
            var item = await _repo.GetByIdAsync(request.Id, request.user);
            if ( item == null ) return Results.NotFound();

            await _repo.DeleteAsync(request.Id);
            return Results.NoContent();
        }

        return Results.BadRequest("Error in validation ID");
    }
}