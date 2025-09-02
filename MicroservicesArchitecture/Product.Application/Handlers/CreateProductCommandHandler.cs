using AutoMapper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.Common.CQRS;
using Shared.Common.Exceptions;
using System;
using System.Threading;
using System.Threading.Tasks;
using Product.Application.Commands;
using Product.Application.DTOs;
using Product.Application.Services;
using Product.Domain.Interfaces;

namespace Product.Application.Handlers
{
    public class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, ProductDto>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateProductCommandHandler> _logger;

        public CreateProductCommandHandler(
            IProductUnitOfWork unitOfWork,
            IAuditService auditService,
            IMapper mapper,
            ILogger<CreateProductCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            if (!await _unitOfWork.Products.IsCodeUniqueAsync(request.Code, null, cancellationToken))
            {
                throw new ValidationException($"Product with code '{request.Code}' already exists");
            }

            var category = await _unitOfWork.Categories.GetByIdAsync(request.CategoryId, cancellationToken);
            if (category == null)
            {
                throw new NotFoundException("Category", request.CategoryId);
            }

            var product = new Domain.Entities.Product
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
                CreatedBy = request.CreatedBy
            };

            await _unitOfWork.Products.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Create audit entry
            await _auditService.CreateAuditAsync(
                product.Id,
                "CREATE",
                null,
                JsonConvert.SerializeObject(product),
                request.CreatedBy,
                cancellationToken);

            _logger.LogInformation("Product {Code} created successfully", product.Code);

            var productDto = _mapper.Map<ProductDto>(product);
            productDto.CategoryName = category.Name;
            productDto.IsLowStock = product.IsLowStock();
            productDto.ProfitMargin = product.GetProfitMargin();

            return productDto;
        }
    }
}