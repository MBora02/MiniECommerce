using System;
using System.Collections.Generic;
using System.Text;

namespace MiniECommerce.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        public int ProfileId { get; set; }

        public int ProductId { get; set; }

        public DateTime FavoriteDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public Profile? Profile { get; set; }

        public Product? Product { get; set; }
    }
}
