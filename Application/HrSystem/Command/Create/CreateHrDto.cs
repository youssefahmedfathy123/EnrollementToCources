using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.HrSystem.Command.Create
{
    public record CreateHrDto(
         string NationalId, string Name, DateTime BirthDate
        ) :ICommand<Result<Guid>>;
    
    
}




