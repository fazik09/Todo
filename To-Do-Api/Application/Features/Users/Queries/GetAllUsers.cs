using To_Do_Api.Domain.Entities;
using To_Do_Api.Domain.Interfaces;
using MediatR;

namespace To_Do_Api.Application.Features.Users.Queries;

public record GetAllUsersQuery() : IRequest<List<User>>;

public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, List<User>>
{
    private readonly IUserRepository _repo;

    public GetAllUsersHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetAllAsync();
    }
}