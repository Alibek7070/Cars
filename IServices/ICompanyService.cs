using Cars2.DTOs.Company;

namespace Cars2.IServices
{
    public interface ICompanyService
    {
        CompanyCreateDTO CompanyCreate(CompanyCreateDTO dto);
        CompanyGetDTO CompanyGetById(int id);
        CompanyUpdateDTO CompanyUpdate(CompanyUpdateDTO dto, int id);
        void CompanyDelete(int id);
        List<CompanyGetDTO> CompanyGetAll();
    }
}
