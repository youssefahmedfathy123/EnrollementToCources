using Application.Messages;
using Gatherly.Domain.Shared;

namespace Application.Auth.Query;

public record LoginQuery(
    string Email , string Password
    ) : IQuery<Result<string>>;



