using To_Do_Api.Application.Features.Users.Commands;
using To_Do_Api.Application.Services;
using Carter;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using To_Do_Api.Infrastructure.Persistance;
using To_Do_Api.Presentation.RequestModels;

namespace To_Do_Api.Presentation.Endpoints;

public class RegisterEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/register/", async (
            [FromServices] IValidator<RegisterRequest> validator,
            [FromServices] IMediator mediator,
            [FromServices] ILogger<Program> logger,
            [FromBody] RegisterRequest request,
            [FromServices] TokenService token,
            [FromServices] TodoDbContext context) => // Добавляем DbContext для проверки
        {
            try
            {
                // 1. Валидация запроса
                var validationResult = await validator.ValidateAsync(request);
                
                if (!validationResult.IsValid)
                {
                    logger.LogInformation("Validation error during registration");
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }

                // 2. Проверка на уникальность логина
                var userExists = context.Users.Any(u => u.Username == request.Username);
                if (userExists)
                {
                    logger.LogInformation("Registration attempt with existing username: {Username}", request.Username);
                    return Results.Conflict("Username already exists");
                }

                // 3. Создание пользователя
                var command = new CreateUserCommand(request);
                var todo = await mediator.Send(command);
                
                // 4. Генерация токена
                return Results.Ok(new { token = token.GenerateToken(todo, request.Username, "User") });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during user registration");
                return Results.Problem(
                    title: "An error occurred while processing your request",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        });
    }
}