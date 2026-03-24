using NZWalksApi.Models.Domains;

namespace NZWalksApi.Repositories
{
    public interface ITokenHandler
    {
        Task<string>CreateTokenAsync(User user);
    }
}
