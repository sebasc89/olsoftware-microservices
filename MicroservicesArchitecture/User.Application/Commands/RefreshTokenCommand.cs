using Shared.Common.CQRS;
using User.Application.DTOs;

namespace User.Application.Commands
{
    public class RefreshTokenCommand : ICommand<AuthResponseDto>
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public string IpAddress { get; set; }
    }
}
