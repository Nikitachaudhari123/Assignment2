using Microsoft.EntityFrameworkCore;

namespace VetClinic.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<VetDoctor> VetDoctors { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<PetProfile> PetProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1-to-1 pet → profile
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Profile)
                .WithOne(pf => pf.Pet)
                .HasForeignKey<PetProfile>(pf => pf.PetId);
        }
    }
}
