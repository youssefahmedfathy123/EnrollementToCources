using Application.Messages;
using Gatherly.Domain.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Application.HrSystem.Command.Delete;

public record DeleteFromHrSystem(
       Guid Id
    )
    :ICommand<Result<string>>;

