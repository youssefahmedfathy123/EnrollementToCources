using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Student.Command.Delete
{
    internal class DeleteStudentHandler : ICommandHandler<DeleteStudent, Result<Guid>>
    {
        public Task<Result<Guid>> Handle(DeleteStudent request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}


