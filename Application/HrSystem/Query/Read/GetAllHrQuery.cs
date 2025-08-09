using Application.HrSystem.Query.Get;
using Application.Messages;

namespace Application.HrSystem.Query.Read;

public record GetAllHrQuery() : IQuery<List<HrDto>>;
