using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> options) : base(options) { }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            List<Difficulty> difficulties = new List<Difficulty>()
            {
                new Difficulty(){Id = Guid.Parse("aeeff588-0d4c-4343-874e-8941065fa9de"), Name = "Easy"},
                new Difficulty(){Id = Guid.Parse("e24de5ea-eeaa-4f2d-bf2f-cac7d0def75e"), Name = "Medium"},
                new Difficulty(){Id = Guid.Parse("07234cbb-e5d5-425f-a42a-1919ec244faa"), Name = "Hard"}
            };
            modelBuilder.Entity<Difficulty>().HasData(difficulties);


            List<Region> regions = new List<Region>()
            {
                new Region(){ Id = Guid.Parse("95878ba5-720d-4c84-be1d-56d6008651ff"), Name = "name1", Code = "code1", RegionImageUrl = "uri1" },
                new Region(){ Id = Guid.Parse("0d98560b-04ea-4e89-b2a8-1684d58e613c"), Name = "name2", Code = "code2", RegionImageUrl = "uri2" },
                new Region(){ Id = Guid.Parse("2c9285e3-78bf-4e9b-8cbf-e36660806491"), Name = "name3", Code = "code3", RegionImageUrl = "uri3" },
                new Region(){ Id = Guid.Parse("d87d890a-6795-409c-8764-ea22982e9d45"), Name = "name4", Code = "code4", RegionImageUrl = "uri4" },
            };
            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}