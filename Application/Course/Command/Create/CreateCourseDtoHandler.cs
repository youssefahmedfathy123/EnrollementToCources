using Application.Command.Create;
using Application.Messages;

namespace Application.Courses.Command.Create
{
    public class CreateCourseDtoHandler : ICommandHandler<CreateCourseDto, string>
    {
        public Task<string> Handle(CreateCourseDto request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
