using Microsoft.EntityFrameworkCore;
using NZWalksApi.Data;
using NZWalksApi.Models.Domains;

namespace NZWalksApi.Repositories
{
    public class WalkDifficultyReposcs : IWalkDifficultyRepo
    {
        private readonly NZWalksDbContext nZWalksDbContext;

        public WalkDifficultyReposcs(NZWalksDbContext nZWalksDbContext)
        {
            this.nZWalksDbContext = nZWalksDbContext;
        }

        public async Task<WalkDifficulty> AddWalkDifficulty(WalkDifficulty walkDifficulty)
        {
            walkDifficulty.Id = Guid.NewGuid();
            await nZWalksDbContext.AddAsync(walkDifficulty);
            await nZWalksDbContext.SaveChangesAsync();// saving the changes of the new guid async 
            return walkDifficulty;
        }

        public async Task<WalkDifficulty> DeleteWalkDifficulty(Guid guid)
        {
            var idExist = await nZWalksDbContext.WalkDifficulty.FindAsync(guid);
            if(idExist!=null)
            {
                nZWalksDbContext.WalkDifficulty.Remove(idExist);
                await nZWalksDbContext.SaveChangesAsync();
                return idExist;

            }
            return null;
        }

        public async Task<IEnumerable<WalkDifficulty>> GetAllAsync()
        {
            return await  nZWalksDbContext.WalkDifficulty.ToListAsync();

        }

        public async Task<WalkDifficulty> GetWalkDifficulty(Guid guid)
        {
            return await nZWalksDbContext.WalkDifficulty.FirstOrDefaultAsync(x => x.Id == guid);
        }

        public async Task<WalkDifficulty> UpdateWalkDifficulty(Guid guid, WalkDifficulty walkDifficulty)
        {
            var result = await nZWalksDbContext.WalkDifficulty.FindAsync(guid);
            if (result == null)
            {
                return null;
            }
            result.Code = walkDifficulty.Code;
            await nZWalksDbContext.SaveChangesAsync();
            return result;
        }
    }
}
