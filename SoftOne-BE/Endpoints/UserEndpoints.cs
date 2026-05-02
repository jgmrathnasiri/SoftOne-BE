using Application.Users.Commands.CreateUser;
using MediatR;
using SoftOne_BE.Auth;

namespace SoftOne_BE.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/users", CreateUserAsync)
            .AllowAnonymous()
            .WithName("CreateUser")
            .WithSummary("Create a new user")
            .WithDescription("Creates a new user with hashed password.")
            .WithTags("Users")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<IResult> CreateUserAsync(
        CreateUserRequest request,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateUserCommand(request.Username, request.Email, request.Password),
            cancellationToken);

        if (!result.IsSuccess)
        {
            if (result.ErrorCode == "validation_error")
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["request"] = [result.ErrorMessage ?? "Validation failed."]
                });
            }

            return Results.Conflict(result.ErrorMessage ?? "Unable to create user.");
        }

        var response = new UserResponse
        {
            Id = result.UserId!.Value,
            Username = result.Username!,
            Email = result.Email!,
            CreatedAt = result.CreatedAt!.Value
        };

        return Results.Created($"/users/{response.Id}", response);
    }
}
