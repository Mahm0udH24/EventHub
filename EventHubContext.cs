using Microsoft.EntityFrameworkCore;

public class EventHubContext : DbContext
{
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<Registration> Registrations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=.;Database=EventHubDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
  
        modelBuilder.ApplyConfiguration(new AttendeeConfiguration());

        modelBuilder.Entity<Event>(eb => {
            eb.HasKey(e => e.EventId);
            eb.Property(e => e.Title).IsRequired().HasMaxLength(200);

          
            eb.HasOne(e => e.ParentEvent)
              .WithMany(e => e.Sessions)
              .HasForeignKey(e => e.ParentEventId)
              .OnDelete(DeleteBehavior.Restrict);

          
            eb.Property<DateTime>("CreatedAt");
            eb.Property<DateTime>("LastModified");
        });

        modelBuilder.Entity<Registration>()
            .HasKey(r => new { r.EventId, r.AttendeeId });

        modelBuilder.Entity<Registration>()
            .HasOne(r => r.Event)
            .WithMany(e => e.Registrations)
            .HasForeignKey(r => r.EventId);

        modelBuilder.Entity<Registration>()
            .HasOne(r => r.Attendee)
            .WithMany(a => a.Registrations)
            .HasForeignKey(r => r.AttendeeId);
    }
}