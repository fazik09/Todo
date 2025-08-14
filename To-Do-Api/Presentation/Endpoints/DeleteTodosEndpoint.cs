using System.Security.Claims;
using To_Do_Api.Application.Commands;
using To_Do_Api.Domain.Entities;
using Carter;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace To_Do_Api.Presentation.Endpoints;

public class DeleteTodosEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/todos/{id}", async (
            [FromServices] IValidator<TodoItem> validator,
            [FromServices] IMediator mediator,
            [FromServices] ILogger<Program> logger,
            [FromRoute] int id,
                ClaimsPrincipal user) =>
        {
            try
            {
                if ( id > 0 )
                {
                    var command = new DeleteTodoCommand(id, user);
                    var todo = await mediator.Send(command);

                    if ( todo == Results.NotFound() )
                    {
                        logger.LogWarning($"The object was not found with id: {id}");
                        return Results.NotFound();
                    }
                
                    return Results.Ok(todo);
                }

                return Results.BadRequest();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting todos");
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