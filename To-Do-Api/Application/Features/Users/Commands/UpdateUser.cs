using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using MediatR;
using To_Do_Api.Presentation.RequestModels;

namespace To_Do_Api.Application.Features.Users.Commands;

public record UpdateUserCommand(User Request) : IRequest<IResult>;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, IResult>
{
    private readonly IUserRepository _repo;

    public UpdateUserHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<IResult> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        if ( request.Request.Id > 0 )
        {
            var item = await _repo.GetByIdAsync(request.Request.Id);
            if ( item == null ) return Results.NotFound();

            item = request.Request;
            await _repo.UpdateAsync(item);
            return Results.Ok();
        }
        
        return Results.BadRequest("Error in validation ID");
    }
}