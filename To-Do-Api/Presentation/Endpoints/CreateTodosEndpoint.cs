using System.Security.Claims;
using To_Do_Api.Application.Commands;
using To_Do_Api.Domain.Entities;
using To_Do_Api.Presentation.RequestModels;
using Carter;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace To_Do_Api.Presentation.Endpoints;

public class CreateTodosEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/todos/", async (
            [FromServices] IValidator<TodoItemRequest> validator, 
            [FromServices] IMediator mediator, 
            [FromServices] ILogger<Program> logger, 
            [FromBody] TodoItemRequest request,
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
                
                var command = new CreateTodoCommand(request, user);
                int todo = await mediator.Send(command);
                
                return Results.Ok(todo);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating todos");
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