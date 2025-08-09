using Application.Messages;

namespace Application.Student.Command.Create
{
    public class CreateStudentDtoHandler : ICommandHandler<CreateStudentDto, string>
    {
        public Task<string> Handle(CreateStudentDto request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}


