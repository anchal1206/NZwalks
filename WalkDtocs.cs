using NZWalksApi.Models.Domains;

namespace NZWalksApi.Models.DTOs
{
    public class WalkDtocs
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Length { get; set; }
        public Guid RegionId { get; set; }
        public Guid WalkDifficultyId { get; set; }
        //nagivation property this will connect back to the region
        public Region Region { get; set; }
        public WalkDifficulty WalkDifficulty { get; set; }
    }
}
