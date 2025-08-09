using Application.Messages;

namespace Application.Enrollement.Query.Read
{
    internal class GetAllEnrollementsHandler : ICommandHandler<GetAllEnrollements, List<EnrollementDto>>
    {
        public Task<List<EnrollementDto>> Handle(GetAllEnrollements request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}

