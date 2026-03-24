using Microsoft.EntityFrameworkCore;
using NZWalksApi.Data;
using NZWalksApi.Models.Domains;
using NZWalksApi.Models.DTOs;

namespace NZWalksApi.Repositories
{
    public class RegionRepo : IRegionRepo
    {
        private readonly NZWalksDbContext nZWalksDbContext;

        public RegionRepo(NZWalksDbContext nZWalksDbContext)
        {
            this.nZWalksDbContext = nZWalksDbContext;
        }

        public async Task<Region> AddAsync(Region region)
        {
            region.Id =  Guid.NewGuid();
            await nZWalksDbContext.AddAsync(region);
            await nZWalksDbContext.SaveChangesAsync();// saving the changes of the new guid async 
            return region;
        }

        public async Task<Region> DeleteAsync(Guid id)
        {
            var region = await this.nZWalksDbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if (region == null)
            {
                return null;
            }
            nZWalksDbContext.Regions.Remove(region);
            nZWalksDbContext.SaveChangesAsync();
            return region;
        }

        public async Task< IEnumerable<Region> > GetAllAsync()
        {
            var retunData = nZWalksDbContext.Regions.ToListAsync();

            return  await retunData;
        }

        public async Task<Region> GetAsync(Guid Id)
        {
            return await this.nZWalksDbContext.Regions.FirstOrDefaultAsync(x => x.Id == Id);

        }

        public async Task<Region> UpdateAsync(Guid id, Region region)
        {
            // get the id of the region that needs to update 
            var existingRegion = await nZWalksDbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            //if updateId returns null then che3ck that null case aswell
            if (existingRegion != null)
            {
               existingRegion.Code = region.Code;
                existingRegion.Name = region.Name;
                existingRegion.Area = region.Area;
                existingRegion.Lat = region.Lat;
                existingRegion.Long = region.Long;
                existingRegion.Population = region.Population;
            }
            await nZWalksDbContext.SaveChangesAsync();
            return existingRegion;

        }
    }
}
