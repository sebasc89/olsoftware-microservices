using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using User.Application.Commands;
using User.Application.DTOs;
using User.Application.Handlers;
using User.Application.Services;
using User.Domain.Constants;
using User.Domain.Entities;
using User.Domain.Interfaces;
using Xunit;
using Shared.Common.Exceptions;

namespace User.Tests.Handlers
{
    public class RegisterUserCommandHandlerTests
    {
        private readonly Mock<IUserUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ITokenService> _tokenServiceMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ILogger<RegisterUserCommandHandler>> _loggerMock;
        private readonly RegisterUserCommandHandler _handler;

        public RegisterUserCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUserUnitOfWork>();
            _tokenServiceMock = new Mock<ITokenService>();
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILogger<RegisterUserCommandHandler>>();

            _handler = new RegisterUserCommandHandler(
                _unitOfWorkMock.Object,
                _tokenServiceMock.Object,
                _mapperMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ValidCommand_ShouldRegisterUserSuccessfully()
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Username = "testuser",
                Email = "test@example.com",
                Password = "Test@123",
                FirstName = "Test",
                LastName = "User",
                IpAddress = "127.0.0.1"
            };

            var role = new Role { Id = 1, Name = UserConstants.Roles.User };
            var refreshToken = new RefreshToken { Token = "refresh_token_123", ExpiresAt = DateTime.UtcNow.AddDays(7) };

            _unitOfWorkMock.Setup(x => x.Users.IsEmailUniqueAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            _unitOfWorkMock.Setup(x => x.Users.IsUsernameUniqueAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            _unitOfWorkMock.Setup(x => x.Roles.GetByNameAsync(UserConstants.Roles.User, It.IsAny<CancellationToken>()))
                .ReturnsAsync(role);
            _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            _tokenServiceMock.Setup(x => x.GenerateAccessToken(It.IsAny<Domain.Entities.User>(), It.IsAny<List<string>>()))
                .Returns(("access_token_123", DateTime.UtcNow.AddHours(1)));
            _tokenServiceMock.Setup(x => x.GenerateRefreshToken(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(refreshToken);

            _mapperMock.Setup(x => x.Map<UserDto>(It.IsAny<Domain.Entities.User>()))
                .Returns(new UserDto { Username = command.Username });

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.AccessToken.Should().Be("access_token_123");
            result.RefreshToken.Should().Be("refresh_token_123");
            result.User.Username.Should().Be(command.Username);

            _unitOfWorkMock.Verify(x => x.Users.AddAsync(It.IsAny<Domain.Entities.User>(), It.IsAny<CancellationToken>()), Times.Once);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_DuplicateEmail_ShouldThrowValidationException()
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Username = "testuser",
                Email = "existing@example.com",
                Password = "Test@123",
                FirstName = "Test",
                LastName = "User"
            };

            _unitOfWorkMock.Setup(x => x.Users.IsEmailUniqueAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_DuplicateUsername_ShouldThrowValidationException()
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Username = "existinguser",
                Email = "test@example.com",
                Password = "Test@123",
                FirstName = "Test",
                LastName = "User"
            };

            _unitOfWorkMock.Setup(x => x.Users.IsEmailUniqueAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            _unitOfWorkMock.Setup(x => x.Users.IsUsernameUniqueAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}