using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
{
    public void Configure(EntityTypeBuilder<Attendee> builder)
    {
        builder.HasKey(a => a.AttendeeId);
        builder.Property(a => a.FullName).IsRequired().HasMaxLength(150);
        builder.Property(a => a.Email).IsRequired();

    
        builder.OwnsOne(a => a.HomeAddress);

        // One-to-One with Badge
        builder.HasOne(a => a.Badge)
               .WithOne(b => b.Attendee)
               .HasForeignKey<Badge>(b => b.AttendeeId);
    }
}   