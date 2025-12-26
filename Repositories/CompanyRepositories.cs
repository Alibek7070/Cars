using Cars2.DbContexts;
using Cars2.IRepositories;
using Cars2.Model;

namespace Cars2.Repositories
{
    public class CompanyRepositories(AppDbContext context) : ICompanyRepository
    {
        public Company AddCompnay(Company company)
        {
            var companies = context.Add(company);
            context.SaveChanges();
            return companies.Entity;
        }

        public List<Company> CompanyGetAll()
        {
            var companies = context.Companies.ToList();
            return companies;
        }

        public Company CompanyUpdate(Company company)
        {
            var companies = context.Companies.Update(company);
            context.SaveChanges();
            return companies.Entity;
        }

        public Company GetById(int id)
        {
            var company = context.Companies.FirstOrDefault(g => g.Id == id);
            return company;
        }

        public void RemoveCompany(Company company)
        {
            context.Remove(company);
            context.SaveChanges();
        }
    }
}
