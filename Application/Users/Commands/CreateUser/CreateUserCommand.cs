using MediatR;

namespace Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand(string Username, string Email, string Password) : IRequest<CreateUserResult>;
