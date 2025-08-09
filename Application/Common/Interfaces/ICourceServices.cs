using Application.Command.Create;
using Application.Command.Delete;
using Application.Command.Update;
using Application.Query.Get;
using Gatherly.Domain.Shared;

namespace Application.Common.Interfaces
{
    public interface ICourceServices
    {
        Task<string> Create(CreateCourseDto input, CancellationToken cancellationToken);
        Task<Result<string>> Update(UpdateCourceDto input, CancellationToken cancellationToken);
        Task<Result<string>> Delete(DeleteCource input, CancellationToken cancellationToken);
        Task<List<CourceDto>> Read();
    }
}


