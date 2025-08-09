using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Enrollement.Command.Update;

public record UpdateEnrollementDto(
        Guid Id, Guid StudentId, Guid CourseId
    ) : ICommand<Result<Guid>>;




