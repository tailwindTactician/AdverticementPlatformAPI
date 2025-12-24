using Application.DTOs;
using AutoMapper;
using Domain.Dtos;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Advertisement -> DTO (без CategoryName, потому что нет Category)
            CreateMap<Advertisement, AdvertisementDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.Ignore()); 

            // DTO -> Advertisement
            CreateMap<CreateAdvertisementDto, Advertisement>();
            CreateMap<UpdateAdvertisementDto, Advertisement>();

            // Category
            CreateMap<CategoryDto, Category>();
            CreateMap<Category, CategoryDto>();

            // Register -> IdentityUser
            CreateMap<RegisterDto, IdentityUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
        }
    }
}