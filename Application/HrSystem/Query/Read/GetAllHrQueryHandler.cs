using Application.Common.Interfaces;
using Application.HrSystem.Query.Read;
using Application.Messages;

namespace Application.HrSystem.Query.Get
{
    public record GetAllHrQueryHandler : IQueryHandler<GetAllHrQuery, List<HrDto>>
    {
        private readonly IHrsystemServices _hrServices;
        public GetAllHrQueryHandler(IHrsystemServices hrServices)
        {
            _hrServices = hrServices;
        }

        public async Task<List<HrDto>> Handle(GetAllHrQuery request, CancellationToken cancellationToken)
        {
            return await _hrServices.Read();
        }
    }
}

