using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Models;
using System.Security.Claims;
using User.Application.DTOs;
using User.Application.Queries;
using User.Domain.Constants;

namespace User.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetById(Guid id)
        {
            var query = new GetUserByIdQuery(id);
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<UserDto>.Ok(result));
        }

        [HttpGet]
        [Authorize(Roles = UserConstants.Roles.Admin)]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<UserDto>>>> GetUsers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null,
            [FromQuery] bool? isActive = null)
        {
            var query = new GetUsersQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                IsActive = isActive
            };

            var result = await _mediator.Send(query);
            return Ok(ApiResponse<PaginatedResponse<UserDto>>.Ok(result));
        }

        [HttpGet("me")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetCurrentUser()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var query = new GetUserByIdQuery(userId);
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<UserDto>.Ok(result));
        }
    }
}