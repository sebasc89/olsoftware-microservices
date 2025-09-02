using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Product.Application.Commands;
using Product.Application.DTOs;
using Product.Application.Handlers;
using Product.Application.Services;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using Shared.Common.Exceptions;

namespace Product.Tests.Handlers
{
    public class CreateProductCommandHandlerTests
    {
        private readonly Mock<IProductUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IAuditService> _auditServiceMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ILogger<CreateProductCommandHandler>> _loggerMock;
        private readonly CreateProductCommandHandler _handler;

        public CreateProductCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IProductUnitOfWork>();
            _auditServiceMock = new Mock<IAuditService>();
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILogger<CreateProductCommandHandler>>();

            _handler = new CreateProductCommandHandler(
                _unitOfWorkMock.Object,
                _auditServiceMock.Object,
                _mapperMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ValidCommand_ShouldCreateProductSuccessfully()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Code = "PROD001",
                Name = "Test Product",
                Description = "Test Description",
                Price = 99.99m,
                Cost = 50.00m,
                Stock = 100,
                MinimumStock = 10,
                CategoryId = 1,
                CreatedBy = "admin"
            };

            var category = new Category { Id = 1, Name = "Electronics" };

            _unitOfWorkMock.Setup(x => x.Products.IsCodeUniqueAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            _unitOfWorkMock.Setup(x => x.Categories.GetByIdAsync(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);
            _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            _mapperMock.Setup(x => x.Map<ProductDto>(It.IsAny<Domain.Entities.Product>()))
                .Returns(new ProductDto { Code = command.Code, Name = command.Name });

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Code.Should().Be(command.Code);
            result.Name.Should().Be(command.Name);

            _unitOfWorkMock.Verify(x => x.Products.AddAsync(It.IsAny<Domain.Entities.Product>(), It.IsAny<CancellationToken>()), Times.Once);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _auditServiceMock.Verify(x => x.CreateAuditAsync(
                It.IsAny<Guid>(),
                "CREATE",
                null,
                It.IsAny<string>(),
                command.CreatedBy,
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_DuplicateCode_ShouldThrowValidationException()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Code = "EXISTING001",
                Name = "Test Product",
                Price = 99.99m,
                CategoryId = 1
            };

            _unitOfWorkMock.Setup(x => x.Products.IsCodeUniqueAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_InvalidCategory_ShouldThrowNotFoundException()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Code = "PROD001",
                Name = "Test Product",
                Price = 99.99m,
                CategoryId = 999
            };

            _unitOfWorkMock.Setup(x => x.Products.IsCodeUniqueAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            _unitOfWorkMock.Setup(x => x.Categories.GetByIdAsync(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Category)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}