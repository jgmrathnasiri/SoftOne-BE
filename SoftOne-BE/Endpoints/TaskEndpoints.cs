using System.Security.Claims;
using Application.Tasks.Commands.CreateTask;
using Application.Tasks.Commands.DeleteTask;
using Application.Tasks.Commands.UpdateTask;
using Application.Tasks.Queries.GetTasksForUser;
using FluentValidation;
using MediatR;
using SoftOne_BE.Tasks;

namespace SoftOne_BE.Endpoints;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tasks", GetTasksForCurrentUserAsync)
            .WithName("GetTasksForCurrentUser")
            .WithSummary("List tasks for the current user")
            .WithDescription("Returns all non-deleted tasks owned by the authenticated user (Basic auth).")
            .WithTags("Tasks")
            .Produces<List<TaskResponse>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound);

        app.MapPost("/tasks", CreateTaskAsync)
            .WithName("CreateTask")
            .WithSummary("Create a new task")
            .WithDescription("Creates a task for an existing user.")
            .WithTags("Tasks")
            .Produces<TaskResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);
        
        app.MapPut("/tasks/{id:guid}", UpdateTaskAsync)
            .WithName("UpdateTask")
            .WithSummary("Update an existing task")
            .WithDescription("Updates task details for an existing task.")
            .WithTags("Tasks")
            .Produces<TaskResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        app.MapDelete("/tasks/{id:guid}", DeleteTaskAsync)
            .WithName("DeleteTask")
            .WithSummary("Delete a task")
            .WithDescription("Soft deletes an existing task.")
            .WithTags("Tasks")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> GetTasksForCurrentUserAsync(
        ClaimsPrincipal user,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var result = await mediator.Send(new GetTasksForUserQuery(userId), cancellationToken);

        if (!result.IsSuccess)
        {
            if (result.ErrorCode == "user_not_found")
            {
                return Results.NotFound(result.ErrorMessage ?? "User not found.");
            }

            return Results.BadRequest(result.ErrorMessage ?? "Unable to retrieve tasks.");
        }

        var response = result.Tasks!
            .Select(t => new TaskResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                CreatedAt = t.CreatedAt,
                UserId = t.UserId
            })
            .ToList();

        return Results.Ok(response);
    }

    private static async Task<IResult> CreateTaskAsync(
        CreateTaskRequest request,
        IValidator<CreateTaskRequest> validator,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await mediator.Send(
            new CreateTaskCommand(
                request.Title,
                request.Description,
                request.Status,
                request.Priority,
                request.DueDate,
                request.UserId),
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

            if (result.ErrorCode == "user_not_found")
            {
                return Results.NotFound(result.ErrorMessage ?? "User not found.");
            }

            return Results.BadRequest(result.ErrorMessage ?? "Unable to create task.");
        }

        var response = new TaskResponse
        {
            Id = result.TaskId!.Value,
            Title = result.Title!,
            Description = result.Description,
            Status = result.Status!.Value,
            Priority = result.Priority!.Value,
            DueDate = result.DueDate,
            CreatedAt = result.CreatedAt!.Value,
            UserId = result.UserId!.Value
        };

        return Results.Created($"/tasks/{response.Id}", response);
    }

    private static async Task<IResult> UpdateTaskAsync(
        Guid id,
        UpdateTaskRequest request,
        IValidator<UpdateTaskRequest> validator,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await mediator.Send(
            new UpdateTaskCommand(
                id,
                request.Title,
                request.Description,
                request.Status,
                request.Priority,
                request.DueDate,
                request.UserId),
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

            if (result.ErrorCode == "task_not_found" || result.ErrorCode == "user_not_found")
            {
                return Results.NotFound(result.ErrorMessage ?? "Resource not found.");
            }

            return Results.BadRequest(result.ErrorMessage ?? "Unable to update task.");
        }

        var response = new TaskResponse
        {
            Id = result.TaskId!.Value,
            Title = result.Title!,
            Description = result.Description,
            Status = result.Status!.Value,
            Priority = result.Priority!.Value,
            DueDate = result.DueDate,
            CreatedAt = result.CreatedAt!.Value,
            UserId = result.UserId!.Value
        };

        return Results.Ok(response);
    }

    private static async Task<IResult> DeleteTaskAsync(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteTaskCommand(id), cancellationToken);

        if (!result.IsSuccess)
        {
            if (result.ErrorCode == "task_not_found")
            {
                return Results.NotFound(result.ErrorMessage ?? "Task not found.");
            }

            return Results.BadRequest(result.ErrorMessage ?? "Unable to delete task.");
        }

        return Results.NoContent();
    }
}
