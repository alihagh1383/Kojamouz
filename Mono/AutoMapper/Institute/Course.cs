using AutoMapper;
using Mono.Data.Institute;
using Mono.DTO.Institute;

namespace Mono.AutoMapper.Institute
{
    public class Course : Profile
    {
        public Course()
        {
            CreateMap<CourseModel, CourseGet>();
            CreateMap<CourseAdd, CourseModel>();
            CreateMap<CourseAdd, Events.Course.Add>();
            CreateMap<CourseEdit, Events.Course.Edit>();
            CreateMap<Events.Course.Add, CourseModel>();
        }
    }
}
