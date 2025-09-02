using MediatR;
using Shared.Common.CQRS;
using User.Application.DTOs;

namespace User.Application.Commands
{
    public class RegisterUserCommand : ICommand<AuthResponseDto>
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IpAddress { get; set; }
    }
}
