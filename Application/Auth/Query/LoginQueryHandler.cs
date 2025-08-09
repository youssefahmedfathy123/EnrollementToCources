using Application.Common.Interfaces;
using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Auth.Query
{
    public class LoginQueryHandler : IQueryHandler<LoginQuery, Result<string>>
    {
        private readonly IAuth _auth;
        public LoginQueryHandler(IAuth auth)
        {
            _auth = auth;
        }
        public async Task<Result<string>> Handle(LoginQuery request, CancellationToken cancellationToken)
        {
            return await _auth.Login(request);
        }
    }
}


