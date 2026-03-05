using AutoMapper;
using simpleHospitalJWT.DataAccess.Entities;
using simpleHospitalJWT.Models.DTOs;

namespace simpleHospitalJWT.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile() 
        {
            CreateMap<UserRegister, User>()
                .ForMember(dest=>dest.Name,
                opt=>opt.MapFrom(src=>src.UserName)).
                ForMember(dest=>dest.PasswordHash,
                opt=>opt.MapFrom(src=>src.Password))
               . ReverseMap();

            CreateMap<UserLogin, User>()
                .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.PasswordHash,
                opt => opt.MapFrom(src => src.Password)).ReverseMap();
        }
    }
}
