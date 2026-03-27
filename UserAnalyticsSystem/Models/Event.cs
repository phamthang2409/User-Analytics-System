using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserAnalyticsSystem.Models
{
    public class Event
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public string EventType { get; set; }

        [Required]
        public string Page { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }
    }
}
