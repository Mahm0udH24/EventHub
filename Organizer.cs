using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


public class Organizer
{
    [Key]
    public int OrganizerId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; }

    public string CompanyName { get; set; }
    public bool IsVerified { get; set; }


    public Profile Profile { get; set; } 
    public List<Event> Events { get; set; } 
}

public class Profile
{
    [Key, ForeignKey("Organizer")]
    public int OrganizerId { get; set; }

    public string Bio { get; set; }
    public string Website { get; set; }
    public string LogoPath { get; set; }

    public Organizer Organizer { get; set; }
}


public class Event
{
    public int EventId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int MaxAttendees { get; set; }


    public int? ParentEventId { get; set; }
    public Event ParentEvent { get; set; }
    public List<Event> Sessions { get; set; }

    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; }

    public List<Registration> Registrations { get; set; } 
}


public class Attendee
{
    public int AttendeeId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }


    public Address HomeAddress { get; set; }

    public Badge Badge { get; set; }
    public List<Registration> Registrations { get; set; }
}

public class Address
{
    public string Street { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string PostalCode { get; set; }
}

public class Badge
{
    public int BadgeId { get; set; }
    public string BadgeNumber { get; set; }
    public DateTime IssuedDate { get; set; }
    public string Tier { get; set; } 

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; }
}


public class Registration
{
    public int EventId { get; set; }
    public Event Event { get; set; }

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; }

    public string Note { get; set; }
    public DateTime RegistrationDate { get; set; }
}