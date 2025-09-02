using AutoMapper;
using Microsoft.Extensions.Logging;
using Shared.Common.CQRS;
using Shared.Common.Exceptions;
using System.Threading;
using System.Threading.Tasks;
using User.Application.DTOs;
using User.Application.Queries;
using User.Domain.Interfaces;

namespace User.Application.Handlers
{
    public class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserDto>
    {
        private readonly IUserUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetUserByIdQueryHandler> _logger;

        public GetUserByIdQueryHandler(
            IUserUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetUserByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetWithRolesAsync(request.Id, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("User not found with id: {UserId}", request.Id);
                throw new NotFoundException("User", request.Id);
            }

            var userDto = _mapper.Map<UserDto>(user);
            userDto.Roles = await _unitOfWork.Users.GetUserRolesAsync(user.Id, cancellationToken);

            return userDto;
        }
    }
}