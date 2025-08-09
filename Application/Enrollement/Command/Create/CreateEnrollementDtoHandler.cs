using Application.Messages;

namespace Application.Enrollement.Command.Create
{
    internal class CreateEnrollementDtoHandler : ICommandHandler<CreateEnrollementDto, string>
    {
        public Task<string> Handle(CreateEnrollementDto request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
