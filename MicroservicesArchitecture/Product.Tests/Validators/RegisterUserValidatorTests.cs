using FluentAssertions;
using User.Application.Commands;
using User.Application.Validators;

namespace User.Tests.Validators
{
    public class RegisterUserValidatorTests
    {
        private readonly RegisterUserValidator _validator;

        public RegisterUserValidatorTests()
        {
            _validator = new RegisterUserValidator();
        }

        [Fact]
        public void Validate_ValidCommand_ShouldPass()
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Username = "validuser123",
                Email = "valid@example.com",
                Password = "ValidPass@123",
                FirstName = "John",
                LastName = "Doe"
            };

            // Act
            var result = _validator.Validate(command);

            // Assert
            result.IsValid.Should().BeTrue();
        }

        [Theory]
        [InlineData("", "Username is required")]
        [InlineData("ab", "Username must be at least 3 characters")]
        [InlineData("user with spaces", "Username can only contain letters, numbers and underscore")]
        public void Validate_InvalidUsername_ShouldFail(string username, string expectedError)
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Username = username,
                Email = "valid@example.com",
                Password = "ValidPass@123",
                FirstName = "John",
                LastName = "Doe"
            };

            // Act
            var result = _validator.Validate(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(x => x.ErrorMessage.Contains(expectedError));
        }

        [Theory]
        [InlineData("", "Email is required")]
        [InlineData("invalid-email", "Email format is invalid")]
        [InlineData("@example.com", "Email format is invalid")]
        public void Validate_InvalidEmail_ShouldFail(string email, string expectedError)
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Username = "validuser",
                Email = email,
                Password = "ValidPass@123",
                FirstName = "John",
                LastName = "Doe"
            };

            // Act
            var result = _validator.Validate(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(x => x.ErrorMessage.Contains(expectedError));
        }

        [Theory]
        [InlineData("", "Password is required")]
        [InlineData("Short1!", "Password must be at least 8 characters")]
        [InlineData("lowercase123!", "Password must contain at least one uppercase letter")]
        [InlineData("UPPERCASE123!", "Password must contain at least one lowercase letter")]
        [InlineData("NoNumbers!", "Password must contain at least one number")]
        [InlineData("NoSpecial123", "Password must contain at least one special character")]
        public void Validate_InvalidPassword_ShouldFail(string password, string expectedError)
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Username = "validuser",
                Email = "valid@example.com",
                Password = password,
                FirstName = "John",
                LastName = "Doe"
            };

            // Act
            var result = _validator.Validate(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(x => x.ErrorMessage.Contains(expectedError));
        }
    }
}