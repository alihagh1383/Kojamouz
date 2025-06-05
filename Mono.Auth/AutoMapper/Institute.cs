using AutoMapper;
using Mono.Auth.Data;
using Mono.Auth.DTO.V1;

namespace Mono.Auth.AutoMapper
{
    public class Institute : Profile
    {
        public Institute()
        {
            CreateMap<InstituteModel, InstituteRegister>();
            CreateMap<InstituteModel, InstituteGetMe>();
            CreateMap<InstituteRegister, Events.Institute.Register>();
            CreateMap<Events.Institute.Register, InstituteModel>();
        }
    }
}
