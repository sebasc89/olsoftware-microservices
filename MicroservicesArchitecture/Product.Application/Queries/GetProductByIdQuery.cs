using Shared.Common.CQRS;
using System;
using Product.Application.DTOs;

namespace Product.Application.Queries
{
    public class GetProductByIdQuery : IQuery<ProductDto>
    {
        public Guid Id { get; set; }

        public GetProductByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}