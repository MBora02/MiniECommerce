using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MiniECommerce.Models
{
    public class Profile
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public ApplicationUser? User { get; set; }

        public ICollection<Order>? Orders { get; set; }

        public ICollection<Favorite>? Favorites { get; set; }

        public ICollection<Contact>? Contacts { get; set; }
    }
}
