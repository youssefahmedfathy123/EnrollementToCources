using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Student.Command.Update
{
    public class UpdateStudentDtoHandler : ICommandHandler<UpdateStudentDto, Result<Guid>>
    {
        public Task<Result<Guid>> Handle(UpdateStudentDto request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}


