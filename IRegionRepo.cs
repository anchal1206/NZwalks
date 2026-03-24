using NZWalksApi.Models.Domains;
using System.Collections.Generic;

namespace NZWalksApi.Repositories
{
    public interface IRegionRepo
    {
        Task<IEnumerable<Region>>GetAllAsync();
        Task<Region> GetAsync(Guid Id);
        Task<Region> AddAsync(Region region);

        Task<Region>DeleteAsync(Guid id);
        Task<Region>UpdateAsync(Guid id, Region region);
    }
}
