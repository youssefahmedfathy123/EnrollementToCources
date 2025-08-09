using Application.Messages;
using Gatherly.Domain.Shared;
using System.Windows.Input;

namespace Application.Auth.Command;

public record RegisterByHrCommand(
    string Name ,string Email, string userName ,string password , Role role
    ) : ICommand<Result<string>>;
    

