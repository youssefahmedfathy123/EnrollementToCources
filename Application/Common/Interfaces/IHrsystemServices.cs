using Application.HrSystem.Command.Create;
using Application.HrSystem.Command.Delete;
using Application.HrSystem.Command.Edit;
using Application.HrSystem.Query.Get;
using Gatherly.Domain.Shared;

namespace Application.Common.Interfaces
{
    public interface IHrsystemServices
    {
        Task<Result<Guid>> Create(CreateHrDto input, CancellationToken cancellationToken);
        Task<Result<string>> Update(EditHrDto input, CancellationToken cancellationToken);
        Task<Result<string>> Delete(DeleteFromHrSystem input, CancellationToken cancellationToken);
        Task<List<HrDto>> Read();

        
    }
}



