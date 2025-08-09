using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Student.Query.Get
{
    public class GetAllStudentsHandler : ICommandHandler<GetAllStudents, List<StudentDto>>
    {
        public Task<List<StudentDto>> Handle(GetAllStudents request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
