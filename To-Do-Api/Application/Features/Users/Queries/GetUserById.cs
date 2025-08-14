using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using MediatR;

namespace To_Do_Api.Application.Features.Users.Queries;
public record GetUserByIdQuery(int Id) : IRequest<User>;

public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, User>
{
    private readonly IUserRepository _repo;

    public GetUserByIdHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<User> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetByIdAsync(request.Id);
    }
}