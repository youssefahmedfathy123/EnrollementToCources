using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Enrollement.Command.Delete
{
    public class DeleteEnrollementHandler : ICommandHandler<DeleteEnrollement, Result<Guid>>
    {
        public Task<Result<Guid>> Handle(DeleteEnrollement request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
