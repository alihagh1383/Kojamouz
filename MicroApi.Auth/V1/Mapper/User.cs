using AutoMapper;
using MicroApi.Auth.V1.DbModels;
using MicroApi.Auth.V1.Dto.Register;

namespace MicroApi.Auth.V1.Mapper
{
    public class User : Profile
    {
        public User()
        {
            CreateMap<Micro.Events.User.RegisterEvent, Dto.Register.ByUsernameAndPasswordRes>()
                .ForMember(p => p.Id, p => p.MapFrom(p => p.Id))
                .ForMember(p => p.Username, p => p.MapFrom(p => p.UserName));

            CreateMap<UserModel, Micro.Events.User.RegisterEvent>()
                .ForMember(p => p.UserName, p => p.MapFrom(p => p.Username))
                .ForMember(p => p.Phone, p => p.MapFrom(p => p.PhoneNumber));

            CreateMap<Dto.Register.ByUsernameAndPasswordReq, Micro.Events.User.RegisterEvent>()
                .ForMember(p => p.Id, p => Guid.CreateVersion7())
                .ForMember(p => p.UserName, p => p.MapFrom(p => p.Username))
                .ForMember(p => p.Password, p => p.MapFrom(p => p.Password));



        }
    }
}
