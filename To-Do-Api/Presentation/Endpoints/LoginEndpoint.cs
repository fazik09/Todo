using To_Do_Api.Application.Services;
using To_Do_Api.Infrastructure.Persistance;
using To_Do_Api.Presentation.RequestModels;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace To_Do_Api.Presentation.Endpoints;

public class LoginEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/login", async (
            [FromServices] IMediator mediator,
            [FromServices] ILogger<Program> logger,
            [FromBody] LoginRequest Request, 
            [FromServices] TodoDbContext _context,
            [FromServices] TokenService token) =>
        {
            try
            {
                var user = _context.Users
                    .FirstOrDefault(x => x.Username == Request.Username);
                Console.WriteLine(user);
                if (user == null || !BCrypt.Net.BCrypt.Verify(Request.Password, user.PasswordHash))
                {
                    return Results.NotFound("Логин или пароль неправильный!");
                }

                Console.WriteLine(user.Role);
                return Results.Ok(new { token = token.GenerateToken(user.Id, user.Username, user.Role) });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching user");
                return Results.Problem(
                    title: "An error occurred while processing your request",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        });
    }
}