using Cars2.DTOs.Car;
using Cars2.IServices;
using Cars2.Model;
using Cars2.Service;
using Microsoft.AspNetCore.Mvc;

namespace Cars2.Controllers
{
    public class CarController : Controller
    {
            private readonly ICarService _carService;

            public CarController(ICarService carService)
            {
                _carService = carService;
            }

        [HttpPost("create-car")]
        public IActionResult CreateCar([FromBody] CarCreateDTO dto)
        {
            try
            {
                var result = _carService.CreateCar(dto);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var result = _carService.GetByIdCar(id);
                if (result == null)
                    return NotFound();
                return Ok(result);
            }

            [HttpGet]
            public IActionResult GetAll()
            {
                var result = _carService.GetAllCar();
                return Ok(result);
            }

            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
            _carService.DeleteCar(id);
                return NoContent();
            }

            [HttpPut]
            public IActionResult Update([FromBody] CarUpdateDTO dto)
            {
                var result = _carService.UpdateCar(dto);
                return Ok(result);
            }

            [HttpGet("pagination")]
            public IActionResult GetPagination([FromQuery] PaginationDTO pageDto)
            {
                var result = _carService.GetPaginationCar(pageDto);
                return Ok(result);
            }

            [HttpPost("filter")]
            public IActionResult Filter([FromBody] CarFilterDTO filter)
            {
                var result = _carService.FilterCar(filter);
                return Ok(result);
            }
        }
    }
