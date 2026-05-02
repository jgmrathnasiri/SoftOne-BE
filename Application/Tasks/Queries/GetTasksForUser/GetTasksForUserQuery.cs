using MediatR;

namespace Application.Tasks.Queries.GetTasksForUser;

public sealed record GetTasksForUserQuery(Guid UserId) : IRequest<GetTasksForUserResult>;
