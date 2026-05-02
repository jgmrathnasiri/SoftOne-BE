using FluentValidation;

namespace SoftOne_BE.Tasks;

public sealed class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Status)
            .Must(v => Enum.IsDefined(typeof(Domain.Enums.TaskStatus), v))
            .WithMessage("Status must be a valid task status.");

        RuleFor(x => x.Priority)
            .Must(v => Enum.IsDefined(typeof(Domain.Enums.TaskPriority), v))
            .WithMessage("Priority must be a valid task priority.");

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
