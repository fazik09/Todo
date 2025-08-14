using To_Do_Api.Application.Commands;
using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using To_Do_Api.Presentation.RequestModels;
using MediatR;

namespace To_Do_Api.Application.Features.Users.Commands;

public record CreateUserCommand(RegisterRequest Request) : IRequest<int>;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, int>
{
    private readonly IUserRepository _repo;

    public CreateUserHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var item = new User
        {
            Id = 0,
            Username = request.Request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Request.Password),
            Role = "User"
        };
        
        await _repo.AddAsync(item);
        return item.Id;
    }
}
