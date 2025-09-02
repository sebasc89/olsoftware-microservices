using AutoMapper;
using Microsoft.Extensions.Logging;
using Shared.Common.CQRS;
using Shared.Common.Exceptions;
using User.Application.Commands;
using User.Application.DTOs;
using User.Application.Services;
using User.Domain.Constants;
using User.Domain.Interfaces;

namespace User.Application.Handlers
{
    public class RegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, AuthResponseDto>
    {
        private readonly IUserUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly ILogger<RegisterUserCommandHandler> _logger;

        public RegisterUserCommandHandler(
            IUserUnitOfWork unitOfWork,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<RegisterUserCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<AuthResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            if (!await _unitOfWork.Users.IsEmailUniqueAsync(request.Email, null, cancellationToken))
            {
                throw new ValidationException(UserConstants.ValidationMessages.EmailAlreadyExists);
            }

            if (!await _unitOfWork.Users.IsUsernameUniqueAsync(request.Username, null, cancellationToken))
            {
                throw new ValidationException(UserConstants.ValidationMessages.UsernameAlreadyExists);
            }

            // Create password hash
            var salt = BCrypt.Net.BCrypt.GenerateSalt();
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, salt);

            // Create new user
            var user = new Domain.Entities.User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash = passwordHash,
                PasswordSalt = salt,
                IsActive = true,
                IsEmailConfirmed = false
            };

            await _unitOfWork.Users.AddAsync(user, cancellationToken);

            // Assign default role
            var userRole = await _unitOfWork.Roles.GetByNameAsync(UserConstants.Roles.User, cancellationToken);
            if (userRole != null)
            {
                user.UserRoles.Add(new Domain.Entities.UserRole
                {
                    UserId = user.Id,
                    RoleId = userRole.Id,
                    AssignedBy = "System"
                });
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var roles = await _unitOfWork.Users.GetUserRolesAsync(user.Id, cancellationToken);
            var (accessToken, expiresAt) = _tokenService.GenerateAccessToken(user, roles);
            var refreshToken = await _tokenService.GenerateRefreshToken(user.Id, request.IpAddress, cancellationToken);

            _logger.LogInformation("User {Username} registered successfully", user.Username);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = expiresAt,
                User = _mapper.Map<UserDto>(user)
            };
        }
    }
}
