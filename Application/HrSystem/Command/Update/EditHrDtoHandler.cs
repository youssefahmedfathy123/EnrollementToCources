using Application.Common.Interfaces;
using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.HrSystem.Command.Edit
{
    public class EditHrDtoHandler : ICommandHandler<EditHrDto, Result<string>>
    {
        private readonly IHrsystemServices _hrServices;
        public EditHrDtoHandler(IHrsystemServices hrServices)
        {
            _hrServices = hrServices;
        }
        public async Task<Result<string>> Handle(EditHrDto request, CancellationToken cancellationToken)
        {
            return await _hrServices.Update(request,cancellationToken);
        }
    }
}


