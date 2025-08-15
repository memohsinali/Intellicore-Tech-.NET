using Intellicore_Tech.Models;
using Microsoft.EntityFrameworkCore;

namespace Intellicore_Tech.Data
{
    public class JobContext:DbContext
    {
        public JobContext(DbContextOptions<JobContext> options) : base(options) { }
        public DbSet<jobsOpening> JobsOpenings { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Store JobStatus as string (optional, for readability)
            modelBuilder.Entity<jobsOpening>()
                        .Property(j => j.Status)
                        .HasConversion<string>();
        }
    }
}
