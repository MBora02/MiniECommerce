using System.Collections.Generic;
using MiniECommerce.Models;

namespace MiniECommerce.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalOrders { get; set; }
        public int TotalContacts { get; set; }
        public List<Order> LatestOrders { get; set; } = new();
        public List<Contact> LatestContacts { get; set; } = new();
    }
}
