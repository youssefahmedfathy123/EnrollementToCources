using Application.Messages;
using Application.Query.Get;

namespace Application.Cource.Query.Get;

public record GetAllCources() : ICommand<List<CourceDto>>;


