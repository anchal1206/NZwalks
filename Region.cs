namespace NZWalksApi.Models.Domains
{
    public class Region
    {
        public Guid Id { get; set; }
        public string  Code { get; set; }
        public string Name { get; set; }
        public double Area { get; set; }
        public double Lat { get; set; }
        public double Long { get; set; }
        public long Population { get; set; }
        // this is the navigation property one region can have multiple walks
        public IEnumerable<Walk>walks { get; set; }
    }
}
