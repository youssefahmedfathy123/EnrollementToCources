using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Command.Update;

public record UpdateCourceDto(
       Guid Id ,string Title ,string Description,string Credits
    ) : ICommand<Result<Guid>>;


