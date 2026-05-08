namespace WebApplication2.Models { 

    using System;
using System.ComponentModel.DataAnnotations;

    public class Event
    {
        [Key]
        public int EventID { get; set; }

        [Required]
        public required string EventName { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public required string Description { get; set; }

        // Link to venue
        public int VenueID { get; set; }
        public Venue? Venue { get; set; }

        // Add this for images
        public string? ImageURL { get; set; }

        // Optional: Navigation property
        
    }
}
