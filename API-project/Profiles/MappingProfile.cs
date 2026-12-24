using AutoMapper;
using API_project.DTOS.clinics;
using API_project.Contexts;
using API_project.Entities;

namespace API_project.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
                {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
           // CreateMap<UpdateClinicStatusDto, Clinic>();
                }

    }
}
