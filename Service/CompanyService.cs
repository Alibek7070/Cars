using AutoMapper;
using Cars2.DTOs.Company;
using Cars2.Exceptions;
using Cars2.IRepositories;
using Cars2.IServices;
using Cars2.Model;
using System.Text.RegularExpressions;

namespace Cars2.Service
{   
    public class CompanyService(IGenericRepository<Company> genericRepository ,IMapper mapper) : ICompanyService
    {
        public CompanyCreateDTO CompanyCreate(CompanyCreateDTO dto)
        {
            var createdto = mapper.Map<Company>(dto);
            genericRepository.Add(createdto);
            return dto;
        }

        public List<CompanyGetDTO> CompanyGetAll()
        {
            var companies = genericRepository.GetAll();
            if (companies is null)
                throw new Exception("companies list bush qaydi");

            var companydto = mapper.Map<List<CompanyGetDTO>>(companies);

            return companydto;
        }

        public CompanyGetDTO CompanyGetById(int id)
        {
            var company = genericRepository.GetById(id);
            if (company is null)
                throw new NotFoundException("bu Companiya mavjud emas");
            var companyDto = mapper.Map<CompanyGetDTO>(company);
            return companyDto;
        }

        public CompanyUpdateDTO CompanyUpdate(CompanyUpdateDTO dto, int id)
        {
            var company = genericRepository.GetById(id);
            if (company == null)
            {
                throw new Exception("bu turdagi Company mavjud emas");
            }

            var companyDto = mapper.Map(dto, company);

            genericRepository.Update(company);

            return dto;
        }

        public void CompanyDelete(int id)
        {
            var company = genericRepository.GetById(id)
                ?? throw new Exception($"bu turdagi company mavjud emas {id}");

            genericRepository.Remove(company);
        }
    }
}
