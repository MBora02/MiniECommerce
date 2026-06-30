using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MiniECommerce.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int ProfileId { get; set; }

        public int ProductId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public Profile? Profile { get; set; }

        public Product? Product { get; set; }
    }
}
