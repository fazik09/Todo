using To_Do_Api.Application.Features.Users.Queries;
using To_Do_Api.Application.Queries;
using Carter;
using MediatR;

namespace To_Do_Api.Presentation.Endpoints;

public class GetUsersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/users/{id}", async (IMediator mediator, int id, ILogger<Program> logger) => 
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

                var query = new GetUserByIdQuery(id);
                var user = await mediator.Send(query);
        
                if (user is null)
                {
                    logger.LogInformation("User not found for ID: {Id}", id);
                    return Results.NotFound(new { 
                        Error = "Not Found",
                        Message = $"User with id {id} not found",
                        RequestedId = id
                    });
                }
        
                return Results.Ok(user);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching user with ID: {Id}", id);
                return Results.Problem(
                    title: "An error occurred while processing your request",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        })
            .RequireAuthorization("Admin");

        app.MapGet("api/users/", async (IMediator mediator, ILogger<Program> logger) =>
        {
            try
            {
                var query = new GetAllUsersQuery();
                var user = await mediator.Send(query);

                if ( user is null )
                {
                    logger.LogInformation("Any user not found");
                    return Results.NotFound(new
                    {
                        Error = "Not Found",
                        Message = $"There is no any user found"
                    });
                }

                return Results.Ok(user);
            }
            catch ( Exception ex )
            {
                logger.LogError(ex, "Error fetching todos");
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