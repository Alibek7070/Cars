using System.ComponentModel.DataAnnotations;

namespace Cars2.DTOs.Company
{
    public class CompanyCreateDTO
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public string Description { get; set; }
    }
}
