using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Enrollement.Command.Delete;

public record DeleteEnrollement(
         Guid Id
    ) : ICommand<Result<Guid>>;


