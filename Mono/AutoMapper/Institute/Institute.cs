using AutoMapper;
using Mono.Data.Institute;
using Mono.DTO.Institute;

namespace Mono.AutoMapper.Institute
{
    public class Institute : Profile
    {
        public Institute()
        {
            CreateMap<InstituteModel, InstituteRegister>();
            CreateMap<InstituteModel, InstituteGetMe>();
            CreateMap<DTO.Institute.InstituteRegister, Events.Institute.Register>();
            CreateMap<Events.Institute.Register, InstituteModel>();
        }
    }
}
