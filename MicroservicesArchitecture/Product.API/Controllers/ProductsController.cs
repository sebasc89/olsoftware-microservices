using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Commands;
using Product.Application.DTOs;
using Product.Application.Queries;
using Shared.Common.Models;
using System.Security.Claims;

namespace Product.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(Guid id)
        {
            var query = new GetProductByIdQuery(id);
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<ProductDto>.Ok(result));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<ProductDto>>>> GetProducts(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null,
            [FromQuery] int? categoryId = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] bool? isLowStock = null)
        {
            var query = new GetProductsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                CategoryId = categoryId,
                IsActive = isActive,
                IsLowStock = isLowStock
            };

            var result = await _mediator.Send(query);
            return Ok(ApiResponse<PaginatedResponse<ProductDto>>.Ok(result));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<ProductDto>>> CreateProduct([FromBody] CreateProductDto request)
        {
            var command = new CreateProductCommand
            {
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Cost = request.Cost,
                Stock = request.Stock,
                MinimumStock = request.MinimumStock,
                CategoryId = request.CategoryId,
                ImageUrl = request.ImageUrl,
                CreatedBy = User.FindFirst(ClaimTypes.Name)?.Value ?? "System"
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ProductDto>.Ok(result, "Product created successfully"));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<ProductDto>>> UpdateProduct(Guid id, [FromBody] UpdateProductDto request)
        {
            var command = new UpdateProductCommand
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Cost = request.Cost,
                Stock = request.Stock,
                MinimumStock = request.MinimumStock,
                CategoryId = request.CategoryId,
                ImageUrl = request.ImageUrl,
                IsActive = request.IsActive,
                UpdatedBy = User.FindFirst(ClaimTypes.Name)?.Value ?? "System"
            };

            var result = await _mediator.Send(command);
            return Ok(ApiResponse<ProductDto>.Ok(result, "Product updated successfully"));
        }
    }
}