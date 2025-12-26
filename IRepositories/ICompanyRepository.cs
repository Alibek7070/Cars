using Cars2.Model;

namespace Cars2.IRepositories
{
    public interface ICompanyRepository
    {
        Company AddCompnay(Company company);
        Company GetById(int id);
        Company CompanyUpdate(Company company);
        void RemoveCompany(Company company);
        List<Company> CompanyGetAll();
    }
}
