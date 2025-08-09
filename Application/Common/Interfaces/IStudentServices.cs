using Application.Enrollement.Command.Create;
using Application.Student.Command.Create;
using Application.Student.Command.Delete;
using Application.Student.Command.Update;
using Application.Student.Query.Get;
using Gatherly.Domain.Shared;

namespace Application.Common.Interfaces
{
    public interface IStudentServices
    {
        Task<string> Create(CreateStudentDto input, CancellationToken cancellationToken);
        Task<Result<string>> Update(UpdateStudentDto input, CancellationToken cancellationToken);
        Task<Result<string>> Delete(DeleteStudent input, CancellationToken cancellationToken);
        Task<List<StudentDto>> Read();
    }
}




