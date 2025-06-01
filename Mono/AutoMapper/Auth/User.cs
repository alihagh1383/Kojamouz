using AutoMapper;
using Mono.Data.Auth;
using Mono.DTO.Auth.V1;
using Mono.Events.User;

namespace Mono.AutoMapper.Auth
{
    public class User : Profile
    {
        public User()
        {
            CreateMap<UserModel, UserGetMeResponse>();
            CreateMap<UserModel, Register>();
            CreateMap<UserModel, PhoneConfierm>();

        }
    }
}
