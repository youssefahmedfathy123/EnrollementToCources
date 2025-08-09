using Application.Messages;
using Gatherly.Domain.Shared;
using System.Windows.Input;

namespace Application.Command.Delete;

public record DeleteCource(
      Guid Id
    ) : ICommand<Result<Guid>>;

