using System.Collections.Generic;
using MiniECommerce.Models;

namespace MiniECommerce.ViewModels
{
    public class UserHomeViewModel
    {
        public List<Announcement> Announcements { get; set; } = new();
        public List<Product> FeaturedProducts { get; set; } = new();
    }
}
