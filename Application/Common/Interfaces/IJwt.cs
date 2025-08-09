using Domain.Entities;

namespace Application.Common.Interfaces
{
    public interface IJwt
    {
        Task<string> GenerateToken(List<string> roles, string? username, string Id);
    }
}


