using NZWalksApi.Models.Domains;

namespace NZWalksApi.Repositories
{
    public interface IWalkDifficultyRepo
    {
        Task<IEnumerable<WalkDifficulty>> GetAllAsync();
        Task<WalkDifficulty> AddWalkDifficulty(WalkDifficulty walkDifficulty);
        Task<WalkDifficulty> GetWalkDifficulty(Guid guid);

        Task<WalkDifficulty> UpdateWalkDifficulty(Guid guid,WalkDifficulty walkDifficulty);
        Task<WalkDifficulty> DeleteWalkDifficulty(Guid guid);

    }
}
