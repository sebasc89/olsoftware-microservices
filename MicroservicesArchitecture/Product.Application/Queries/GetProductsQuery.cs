using Shared.Common.CQRS;
using Shared.Common.Models;
using Product.Application.DTOs;

namespace Product.Application.Queries
{
    public class GetProductsQuery : IQuery<PaginatedResponse<ProductDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsLowStock { get; set; }
    }
}