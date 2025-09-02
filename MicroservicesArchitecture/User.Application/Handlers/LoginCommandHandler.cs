using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Common.CQRS;
using Shared.Common.Exceptions;
using System.Threading;
using System.Threading.Tasks;
using User.Application.Commands;
using User.Application.DTOs;
using User.Application.Services;
using User.Domain.Constants;
using User.Domain.Interfaces;

namespace User.Application.Handlers
{
    public class LoginCommandHandler : ICommandHandler<LoginCommand, AuthResponseDto>
    {
        private readonly IUserUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly ILogger<LoginCommandHandler> _logger;

        public LoginCommandHandler(
            IUserUnitOfWork unitOfWork,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<LoginCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(request.Username, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("Login attempt failed for username: {Username}", request.Username);
                throw new UnauthorizedException(UserConstants.ValidationMessages.InvalidCredentials);
            }

            if (user.IsLockedOut())
            {
                _logger.LogWarning("Login attempt for locked account: {Username}", request.Username);
                throw new UnauthorizedException(UserConstants.ValidationMessages.AccountLocked);
            }

            if (!user.IsActive)
            {
                _logger.LogWarning("Login attempt for inactive account: {Username}", request.Username);
                throw new UnauthorizedException(UserConstants.ValidationMessages.AccountInactive);
            }

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                user.RecordFailedLoginAttempt();
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogWarning("Invalid password for user: {Username}", request.Username);
                throw new UnauthorizedException(UserConstants.ValidationMessages.InvalidCredentials);
            }

            user.RecordSuccessfulLogin();
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate tokens
            var roles = await _unitOfWork.Users.GetUserRolesAsync(user.Id, cancellationToken);
            var (accessToken, expiresAt) = _tokenService.GenerateAccessToken(user, roles);
            var refreshToken = await _tokenService.GenerateRefreshToken(user.Id, request.IpAddress, cancellationToken);

            _logger.LogInformation("User {Username} logged in successfully", user.Username);

            var userDto = _mapper.Map<UserDto>(user);
            userDto.Roles = roles;

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = expiresAt,
                User = userDto
            };
        }
    }
}
