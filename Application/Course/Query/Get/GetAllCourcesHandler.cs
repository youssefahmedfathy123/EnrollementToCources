using Application.Messages;
using Application.Query.Get;

namespace Application.Cource.Query.Get
{
    public class GetAllCourcesHandler : ICommandHandler<GetAllCources, List<CourceDto>>
    {
        public Task<List<CourceDto>> Handle(GetAllCources request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}



