using Shared.Common.CQRS;
using Shared.Common.Models;
using User.Application.DTOs;

namespace User.Application.Queries
{
    public class GetUsersQuery : IQuery<PaginatedResponse<UserDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public bool? IsActive { get; set; }
    }
}
