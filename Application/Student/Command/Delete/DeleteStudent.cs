using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Student.Command.Delete;

public record DeleteStudent(
         Guid Id
    ) : ICommand<Result<Guid>>;


