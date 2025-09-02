using AutoMapper;
using User.Application.DTOs;

namespace User.Application.Mappings
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<Domain.Entities.User, UserDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.GetFullName()));

            CreateMap<RegisterUserDto, Commands.RegisterUserCommand>();
            CreateMap<LoginDto, Commands.LoginCommand>();
        }
    }
}