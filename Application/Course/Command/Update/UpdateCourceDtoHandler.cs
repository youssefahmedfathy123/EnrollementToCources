using Application.Command.Update;
using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Cource.Command.Update;

public class UpdateCourceDtoHandler : ICommandHandler<UpdateCourceDto, Result<Guid>>
{
    public Task<Result<Guid>> Handle(UpdateCourceDto request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
   
