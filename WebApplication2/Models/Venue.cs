namespace WebApplication2.Models { 

    using System;
using System.ComponentModel.DataAnnotations;

    public class Venue
    {
        [Key]
        public int VenueID { get; set; }

        [Required]
        public required string  VenueName { get; set; }

        [Required]
        public string Location { get; set; }

        [Range(1, 10000)]
        public int Capacity { get; set; }

        
        public required string ImageURL { get; set; }
    }
}
