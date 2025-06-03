using AutoMapper;
using Mono.Auth.Data;
using Mono.Auth.DTO.V1;
using Mono.Events.User;

namespace Mono.Auth.AutoMapper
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
