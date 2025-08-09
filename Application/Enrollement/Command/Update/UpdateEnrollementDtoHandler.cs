using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Enrollement.Command.Update
{
    internal class UpdateEnrollementDtoHandler : ICommandHandler<UpdateEnrollementDto, Result<Guid>>
    {
        public Task<Result<Guid>> Handle(UpdateEnrollementDto request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}


