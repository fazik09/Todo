using System.Security.Claims;
using To_Do_Api.Application.Commands;
using To_Do_Api.Domain.Entities;
using Carter;
using FluentValidation;
using Hangfire.Logging;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace To_Do_Api.Presentation.Endpoints;

public class UpdateTodosEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/todos/", async (
            [FromServices] IValidator<TodoItem> validator,
            [FromServices] IMediator mediator,
            [FromServices] ILogger<Program> logger,
            [FromBody] TodoItem request,
                ClaimsPrincipal user) =>
        {
            try
            {
                var validationResult = await validator.ValidateAsync(request);
                
                if (!validationResult.IsValid)
                {
                    logger.LogInformation("Error with Validation");
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }
                
                var command = new UpdateTodoCommand(request.Id, request.Title, request.Description, request.isCompleted, user);
                var todo = await mediator.Send(command);

                if ( todo == Results.NotFound() )
                {
                    logger.LogWarning($"The object was not found with id: {request.Id}");
                    return Results.NotFound();
                }
                
                return Results.Ok(todo);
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
            .RequireAuthorization();
    }
}