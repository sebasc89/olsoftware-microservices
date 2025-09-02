using Shared.Common.Interfaces;
using System;

namespace Product.Domain.Entities
{
    public class Product : IAuditableEntity
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int Stock { get; set; }
        public int MinimumStock { get; set; }
        public int CategoryId { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }

        public virtual Category Category { get; set; }

        public Product()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }

        public bool IsLowStock()
        {
            return Stock <= MinimumStock;
        }

        public decimal GetProfitMargin()
        {
            if (Price == 0) return 0;
            return ((Price - Cost) / Price) * 100;
        }
    }
}