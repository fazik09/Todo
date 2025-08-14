using To_Do_Api.Application.Commands;
using To_Do_Api.Application.Features.Users.Commands;
using To_Do_Api.Domain.Entities;
using To_Do_Api.Presentation.RequestModels;
using Carter;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace To_Do_Api.Presentation.Endpoints;

public class CreateUsersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/users/", async (
            [FromServices] IValidator<RegisterRequest> validator, 
            [FromServices] IMediator mediator, 
            [FromServices] ILogger<Program> logger, 
            [FromBody] RegisterRequest request) =>
        {
            try
            {
                var validationResult = await validator.ValidateAsync(request);
                
                if (!validationResult.IsValid)
                {
                    logger.LogInformation("Error with Validation");
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }
                
                var command = new CreateUserCommand(request);
                var todo = await mediator.Send(command);
                
                return Results.Ok(todo);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating user");
                return Results.Problem(
                    title: "An error occurred while processing your request",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        })
            .RequireAuthorization("Admin");
    }
}