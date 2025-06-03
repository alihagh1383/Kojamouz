using AutoMapper;
using Mono.Institute.Data;
using Mono.Institute.DTO;

namespace Mono.Institute.AutoMapper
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
