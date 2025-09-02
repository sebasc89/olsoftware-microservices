using Shared.Common.CQRS;
using User.Application.DTOs;

namespace User.Application.Commands
{
    public class LoginCommand : ICommand<AuthResponseDto>
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string IpAddress { get; set; }
    }
}
