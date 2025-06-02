using AutoMapper;
using Mono.Data.Institute;
using Mono.DTO.Institute;

namespace Mono.AutoMapper.Institute
{
    public class Professor : Profile
    {
        public Professor()
        {
            CreateMap<ProfessorAdd, Events.Professor.Add>();
            CreateMap<ProfessorModel, DTO.Institute.ProfessorGet>();
        }
    }
}
