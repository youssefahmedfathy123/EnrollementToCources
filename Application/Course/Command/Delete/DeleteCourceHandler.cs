using Application.Command.Delete;
using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Cource.Command.Delete
{
    public class DeleteCourceHandler : ICommandHandler<DeleteCource, Result<Guid>>
    {
        public Task<Result<Guid>> Handle(DeleteCource request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
