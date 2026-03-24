using Microsoft.EntityFrameworkCore;
using NZWalksApi.Models.Domains;

namespace NZWalksApi.Data
{
    public class NZWalksDbContext:DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> options):base(options)
        {
            
        }
        public DbSet<Region> Regions { get; set; }
        public DbSet<WalkDifficulty> WalkDifficulty { get; set; }
        public DbSet<Walk> Walks { get; set; }
    }
}
