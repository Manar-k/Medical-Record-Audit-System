using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // EDIT:Each DbSet maps to a table in your database must be same as table sql name
    public DbSet<Visit> Visits { get; set; }
    public DbSet<VTE> VTE { get; set; }
    public DbSet<MULTIDISCIPLINARY> MULTIDISCIPLINARY { get; set; }

    public DbSet<User> SystemUsers { get; set; }
    public DbSet<AssignedTasks> AssignedTasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Visit → VTE (one to many)
        modelBuilder.Entity<Visit>()
            .HasMany(v => v.VTE)
            .WithOne(vte => vte.Visit)
            .HasForeignKey(vte => vte.VISIT_ID)
            .OnDelete(DeleteBehavior.Cascade);  // delete VTE when Visit deleted

        // Visit → Multidisciplinary (one to many)
        modelBuilder.Entity<Visit>()
            .HasMany(v => v.MULTIDISCIPLINARY)
            .WithOne(m => m.Visit)
            .HasForeignKey(m => m.VISIT_ID)
            .OnDelete(DeleteBehavior.Cascade);  // delete Multi when Visit deleted
    }
}