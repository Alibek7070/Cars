using AutoMapper;
using Cars2.DTOs.Company;
using Cars2.DTOs.Car;
using Cars2.Model;

namespace Cars2.Mapping
{
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<CompanyCreateDTO, Company>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
            CreateMap<Company, CompanyGetDTO>();
            CreateMap<CompanyUpdateDTO, Company>();

            CreateMap<CarCreateDTO, Car>();
            CreateMap<Car, CarGetDTO>();
        }
    }
}
