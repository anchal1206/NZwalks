namespace NZWalksApi.Models.DTOs
{
    public class AddWalkReq
    {
        // here the id property is not there beacuse we don't trust the client that it will provide the unique id 
        public string Name { get; set; }
        public double Length { get; set; }
        public Guid RegionId { get; set; }
        public Guid WalkDifficultyId { get; set; }
    }
}
