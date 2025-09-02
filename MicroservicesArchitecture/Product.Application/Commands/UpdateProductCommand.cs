using Shared.Common.CQRS;
using System;
using Product.Application.DTOs;

namespace Product.Application.Commands
{
    public class UpdateProductCommand : ICommand<ProductDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int Stock { get; set; }
        public int MinimumStock { get; set; }
        public int CategoryId { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public string UpdatedBy { get; set; }
    }
}