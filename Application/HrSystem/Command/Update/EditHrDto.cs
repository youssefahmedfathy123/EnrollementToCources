using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.HrSystem.Command.Edit
{
    public record EditHrDto(
       Guid Id, string NationalId, string Name, DateTime BirthDate
        ) : ICommand<Result<string>>;
}


