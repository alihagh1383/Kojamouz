using AutoMapper;
using Mono.Institute.Data;
using Mono.Institute.DTO;

namespace Mono.Institute.AutoMapper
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
