using AutoMapper;
using BookStore.Application.DataTransferObjects;
using BookStore.Application.Features.Authentication.Commands.Login;
using BookStore.Application.Features.Authentication.Commands.Refresh;
using BookStore.Application.Features.Authentication.Commands.Register;
using BookStore.Persistence.Models;

namespace BookStore.Persistence.Mappings
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<RegisterDto, User>();
            CreateMap<RegisterCommand, RegisterDto>();
            CreateMap<LoginCommand, LoginDto>();
            CreateMap<RefreshCommand, TokenDto>();
        }
    }
}
