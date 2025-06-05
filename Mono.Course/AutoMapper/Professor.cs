using AutoMapper;
using Mono.Course.Data;
using Mono.Course.DTO;

namespace Mono.Institute.AutoMapper
{
    public class Professor : Profile
    {
        public Professor()
        {
            CreateMap<ProfessorAdd, Events.Professor.Add>();
            CreateMap<ProfessorModel, ProfessorGet>();
        }
    }
}
