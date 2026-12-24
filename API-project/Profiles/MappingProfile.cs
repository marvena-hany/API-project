using API_project.DTOS.doctors;
using API_project.Entities;
using AutoMapper;

namespace API_project.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.ToString()));

            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
