using Microsoft.EntityFrameworkCore;
using NZWalksApi.Data;
using NZWalksApi.Models.Domains;
using System;

namespace NZWalksApi.Repositories
{
    public class WalksRepos : IWalksRepos
    {
        private readonly NZWalksDbContext nZWalksDbContext;

        public WalksRepos(NZWalksDbContext nZWalksDbContext)
        {
            this.nZWalksDbContext = nZWalksDbContext;
        }

        public async Task<Walk> AddAsync(Walk walk)
        {
            // Assign new Id
            walk.Id = Guid.NewGuid();

            await nZWalksDbContext.Walks.AddAsync(walk);
            await nZWalksDbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk> DeleteAsync(Guid id)
        {
            var existingWalk = await nZWalksDbContext.Walks.FindAsync(id);
            if (existingWalk != null)
            {
                nZWalksDbContext.Walks.Remove(existingWalk);
                await nZWalksDbContext.SaveChangesAsync();
                return existingWalk;
            }

            return null; // <-- ensures all paths return a value
        }


        public async Task<IEnumerable<Walk>> GetAllAsync()
        {
            return await nZWalksDbContext.Walks
                .Include(x=>x.Region)
                .Include(x=>x.WalkDifficulty)
                .ToListAsync();
      
        }

        public async Task<Walk> GetWalkAsync(Guid guid)
        {
            return await nZWalksDbContext.Walks
                         .Include(x => x.Region)
                .Include(x => x.WalkDifficulty)
                .FirstOrDefaultAsync(x => x.Id == guid);
        }

        public async Task<Walk> UpdateAsync(Guid guid, Walk walk)
        {
            var existingWalk = await nZWalksDbContext.Walks.FindAsync(guid);
            if(existingWalk!= null)
            {
                existingWalk.Length = walk.Length;
                existingWalk.Name = walk.Name;
                existingWalk.WalkDifficultyId = walk.WalkDifficultyId;
                existingWalk.RegionId = walk.RegionId;
                await nZWalksDbContext.SaveChangesAsync(); // this is important if not added the database changes will not be saved 
                return existingWalk;
            }
            return null;
        }
    }
}
