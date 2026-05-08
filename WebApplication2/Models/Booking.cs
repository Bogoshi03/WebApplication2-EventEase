namespace WebApplication2.Models { 

    using System;
using System.ComponentModel.DataAnnotations;

    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

    }
}
