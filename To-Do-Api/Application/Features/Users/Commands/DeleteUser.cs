using To_Do_Api.Domain.Interfaces;
using MediatR;

namespace To_Do_Api.Application.Features.Users.Commands;

public record DeleteUserCommand(int Id) : IRequest <IResult>;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, IResult>
{
    private readonly IUserRepository _repo;

    public DeleteUserHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<IResult> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        if ( request.Id > 0 )
        {
            var item = await _repo.GetByIdAsync(request.Id);
            if ( item == null ) return Results.NotFound();

            await _repo.DeleteAsync(request.Id);
            return Results.NoContent();
        }
        return Results.BadRequest("Error in validation ID");
    }
}