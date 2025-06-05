using AutoMapper;
using Mono.Auth.Data;
using Mono.Auth.DTO.V1;

namespace Mono.Auth.AutoMapper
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
