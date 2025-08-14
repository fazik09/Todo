using To_Do_Api.Application.Queries;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace To_Do_Api.Presentation.Endpoints;

public class GetTodosEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/todos/{id}", async (
            [FromServices]IMediator mediator, 
            int id, 
            [FromServices] ILogger<Program> logger,
            ClaimsPrincipal user) => 
        {
            try
            {
                if (id <= 0)
                {
                    logger.LogWarning("Invalid ID requested: {Id}", id);
                    return Results.BadRequest(new { 
                        Error = "Invalid ID",
                        Message = "ID must be a positive integer",
                        RequestedId = id
                    });
                }

                var query = new GetTodoByIdQuery(id, user);
                var todo = await mediator.Send(query);
        
                if (todo is null)
                {
                    logger.LogInformation("Todo not found for ID: {Id}", id);
                    return Results.NotFound(new { 
                        Error = "Not Found",
                        Message = $"Todo with id {id} not found",
                        RequestedId = id
                    });
                }
        
                return Results.Ok(todo);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching todo with ID: {Id}", id);
                return Results.Problem(
                    title: "An error occurred while processing your request",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        });

        app.MapGet("api/todos/", async (
                [FromServices] IMediator mediator, 
                [FromServices] ILogger<Program> logger,
                ClaimsPrincipal user) =>
        {
            try
            {
                var query = new GetAllTodosQuery(user);
                var todo = await mediator.Send(query);
        
                if (todo is null)
                {
                    logger.LogInformation("Any Todo not found");
                    return Results.NotFound(new { 
                        Error = "Not Found",
                        Message = $"There is no any todo found"
                    });
                }
        
                return Results.Ok(todo);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching todos");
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