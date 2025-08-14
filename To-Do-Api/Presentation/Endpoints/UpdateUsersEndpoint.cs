using To_Do_Api.Application.Commands;
using To_Do_Api.Application.Features.Users.Commands;
using To_Do_Api.Application.Validators;
using To_Do_Api.Domain.Entities;
using Carter;
using FluentValidation;
using Hangfire.Logging;
using MediatR;
using To_Do_Api.Presentation.RequestModels;
using Microsoft.AspNetCore.Mvc;

namespace To_Do_Api.Presentation.Endpoints;

public class UpdateUsersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/users/", async (
            [FromServices] IValidator<RegisterRequest> validator,
            [FromServices] IMediator mediator,
            [FromServices] ILogger<Program> logger,
            [FromBody] User request) =>
        {
            try
            {
                var validationResult = 
                    await validator.ValidateAsync(new RegisterRequest(request.Username, request.PasswordHash));
                
                if (!validationResult.IsValid || !(request.Id > 0))
                {
                    logger.LogInformation("Error with Validation");
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }
                
                var command = new UpdateUserCommand(request);
                var user = await mediator.Send(command);

                if ( user == Results.NotFound() )
                {
                    logger.LogWarning($"The object was not found with id: {request.Id}");
                    return Results.NotFound();
                }
                
                return Results.Ok(user);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating todos");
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