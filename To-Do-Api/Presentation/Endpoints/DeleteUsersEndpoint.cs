using To_Do_Api.Application.Commands;
using To_Do_Api.Application.Features.Users.Commands;
using To_Do_Api.Domain.Entities;
using Carter;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace To_Do_Api.Presentation.Endpoints;

public class DeleteUsersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/users/{id}", async (
            [FromServices] IMediator mediator,
            [FromServices] ILogger<Program> logger,
            [FromRoute] int id) =>
        {
            try
            {
                if ( id > 0 )
                {
                    var command = new DeleteUserCommand(id);
                    var user = await mediator.Send(command);

                    if ( user == Results.NotFound() )
                    {
                        logger.LogWarning($"The object was not found with id: {id}");
                        return Results.NotFound();
                    }
                
                    return Results.NoContent();
                }

                return Results.BadRequest($"Error in validation id: {id}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting users");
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