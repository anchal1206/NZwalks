namespace NZWalksApi.Models.DTOs
{
    public class RegionRequest
    {
        // her in this request region DTo we don't have the Id property which was define in the region becasue the id can't be create by the user itself and her the id is guid.
        public string Code { get; set; }
        public string Name { get; set; }
        public double Area { get; set; }
        public double Lat { get; set; }
        public double Long { get; set; }
        public long Population { get; set; }
    }
}
