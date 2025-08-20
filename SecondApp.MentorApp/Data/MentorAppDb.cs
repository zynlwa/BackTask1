using Microsoft.EntityFrameworkCore;
using SecondApp.MentorApp.Models;

namespace SecondApp.MentorApp.Data
{
    public class MentorAppDb:DbContext
    {
        public MentorAppDb(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Hero> Heroes { get; set; }
        public DbSet<WhyUs> WhyUses { get; set; }
        public DbSet<Feature> Features { get; set; }
    }
}
