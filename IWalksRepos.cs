using NZWalksApi.Models.Domains;

namespace NZWalksApi.Repositories
{
    public interface IWalksRepos
    {
     
        Task<IEnumerable<Walk>>GetAllAsync();
        Task<Walk> GetWalkAsync(Guid guid);
        Task<Walk> AddAsync(Walk walk);
        Task<Walk> UpdateAsync(Guid guid, Walk walk);
        Task<Walk> DeleteAsync(Guid id);
    }
}
