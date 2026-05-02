using Application.Abstractions;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher<User> passwordHasher) : IRequestHandler<CreateUserCommand, CreateUserResult>
{
    public async Task<CreateUserResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return new CreateUserResult
            {
                ErrorCode = "validation_error",
                ErrorMessage = "Username, email and password are required."
            };
        }

        var normalizedUsername = request.Username.Trim();
        var normalizedEmail = request.Email.Trim();

        var existingByUsername = await userRepository.GetByUsernameAsync(normalizedUsername, cancellationToken);
        if (existingByUsername is not null)
        {
            return new CreateUserResult
            {
                ErrorCode = "username_conflict",
                ErrorMessage = "Username is already taken."
            };
        }

        var existingByEmail = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingByEmail is not null)
        {
            return new CreateUserResult
            {
                ErrorCode = "email_conflict",
                ErrorMessage = "Email is already registered."
            };
        }

        var user = new User
        {
            Username = normalizedUsername,
            Email = normalizedEmail
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateUserResult
        {
            IsSuccess = true,
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }
}
