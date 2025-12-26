using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Cars2.DTOs.Company;
using Cars2.IServices;
using Cars2.Service;

namespace Cars2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompanyController(ICompanyService service) : ControllerBase
{
    [HttpPost("Company-create")]
    public IActionResult CreateCompany(CompanyCreateDTO dto)
    {
        var response = service.CompanyCreate(dto);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public IActionResult GetByIdComapny(int id)
    {
        return Ok(service.CompanyGetById(id));
    }

    [HttpPut("{id}")]
    public IActionResult UpdateCompany(CompanyUpdateDTO dto, int id)
    {
        return Ok(service.CompanyUpdate(dto, id));
    }

    [HttpDelete("{id}")]
    public void DeleteCompany(int id)
    {
        service.CompanyDelete(id);
    }

    [HttpGet]
    public IActionResult GetAllCompany()
    {
        return Ok(service.CompanyGetAll());
    }
}

