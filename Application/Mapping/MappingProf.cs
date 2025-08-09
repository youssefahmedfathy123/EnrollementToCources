using Application.Command.Create;
using Application.Command.Update;
using Application.HrSystem.Command.Create;
using Application.HrSystem.Command.Edit;
using Application.HrSystem.Query.Get;
using Application.Query.Get;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping
{
    public class MappingProf : Profile
    {
        public MappingProf()
        {
            // Hr
            CreateMap<Hr, CreateHrDto>().ReverseMap();
            CreateMap<Hr, EditHrDto>().ReverseMap();
            CreateMap<Hr, HrDto>().ReverseMap();

            // Cource
            CreateMap<Course, CreateCourseDto>().ReverseMap();
            CreateMap<Course, UpdateCourceDto>().ReverseMap();
            CreateMap<Course, CourceDto>().ReverseMap();


            // Student 


        }
    }
}

