using Application.Auth.Command;
using Application.Auth.Query;
using Gatherly.Domain.Shared;

namespace Application.Common.Interfaces
{
    public interface IAuth
    {
        Task<Result<string>> HrSystem(RegisterByHrCommand input);
        Task<Result<string>> Login(LoginQuery login);

    }
}


