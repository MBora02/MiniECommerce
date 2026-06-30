using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MiniECommerce.Models
{
    public class Contact
    {
        public int Id { get; set; }

        public int ProfileId { get; set; }

        [Required]
        [StringLength(200)]
        public string Subject { get; set; }

        [Required]
        [StringLength(1000)]
        public string Message { get; set; }

        public DateTime SentDate { get; set; } = DateTime.Now;

        // Navigation Property
        public Profile? Profile { get; set; }
    }
}
