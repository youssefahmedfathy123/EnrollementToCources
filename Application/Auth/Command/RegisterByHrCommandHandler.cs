using Application.Common.Interfaces;
using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Auth.Command
{
    public class RegisterByHrCommandHandler : ICommandHandler<RegisterByHrCommand, Result<string>>
    {
        private readonly IAuth _auth;
        public RegisterByHrCommandHandler(IAuth auth)
        {
            _auth = auth;   
        }
        public async Task<Result<string>> Handle(RegisterByHrCommand request, CancellationToken cancellationToken)
        {
            return await _auth.HrSystem(request);
        }
    }
}


