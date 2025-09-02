using FluentAssertions;

namespace Product.Tests.Entities
{
    public class ProductTests
    {
        [Fact]
        public void IsLowStock_WhenStockBelowMinimum_ShouldReturnTrue()
        {
            // Arrange
            var product = new Domain.Entities.Product
            {
                Stock = 5,
                MinimumStock = 10
            };

            // Act
            var result = product.IsLowStock();

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void IsLowStock_WhenStockEqualToMinimum_ShouldReturnTrue()
        {
            // Arrange
            var product = new Domain.Entities.Product
            {
                Stock = 10,
                MinimumStock = 10
            };

            // Act
            var result = product.IsLowStock();

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void IsLowStock_WhenStockAboveMinimum_ShouldReturnFalse()
        {
            // Arrange
            var product = new Domain.Entities.Product
            {
                Stock = 15,
                MinimumStock = 10
            };

            // Act
            var result = product.IsLowStock();

            // Assert
            result.Should().BeFalse();
        }

        [Theory]
        [InlineData(100, 60, 40)]
        [InlineData(50, 30, 40)]
        [InlineData(200, 100, 50)]
        public void GetProfitMargin_ShouldCalculateCorrectly(decimal price, decimal cost, decimal expectedMargin)
        {
            // Arrange
            var product = new Domain.Entities.Product
            {
                Price = price,
                Cost = cost
            };

            // Act
            var result = product.GetProfitMargin();

            // Assert
            result.Should().Be(expectedMargin);
        }

        [Fact]
        public void GetProfitMargin_WhenPriceIsZero_ShouldReturnZero()
        {
            // Arrange
            var product = new Domain.Entities.Product
            {
                Price = 0,
                Cost = 50
            };

            // Act
            var result = product.GetProfitMargin();

            // Assert
            result.Should().Be(0);
        }
    }
}