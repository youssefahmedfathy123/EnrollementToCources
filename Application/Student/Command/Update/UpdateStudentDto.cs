using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Student.Command.Update;

public record UpdateStudentDto(
        Guid Id, string FullName, string Email, DateTime DateOfBirth
    ) : ICommand<Result<Guid>>;


