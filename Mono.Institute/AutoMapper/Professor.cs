using AutoMapper;
using Mono.Institute.Data;
using Mono.Institute.DTO;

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
