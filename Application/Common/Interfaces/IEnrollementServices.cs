using Application.Enrollement.Command.Create;
using Application.Enrollement.Command.Delete;
using Application.Enrollement.Command.Update;
using Application.Enrollement.Query.Read;
using Gatherly.Domain.Shared;

namespace Application.Common.Interfaces
{
    public interface IEnrollementServices
    {
        Task<string> Create(CreateEnrollementDto input, CancellationToken cancellationToken);
        Task<Result<DateTime>> Update(UpdateEnrollementDto input, CancellationToken cancellationToken);
        Task<Result<DateTime>> Delete(DeleteEnrollement input, CancellationToken cancellationToken);
        Task<List<EnrollementDto>> Read();
    }
}


