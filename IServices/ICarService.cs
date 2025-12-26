using Cars2.DTOs.Car;
using Cars2.Shared;

namespace Cars2.IServices
{
    public interface ICarService
    {
        CarGetDTO CreateCar(CarCreateDTO dto);
        CarGetDTO GetByIdCar(int id);
        List<CarGetDTO> GetAllCar();
        void DeleteCar(int id);
        CarUpdateDTO UpdateCar(CarUpdateDTO car);
        GetPaginationDto<CarGetDTO> GetPaginationCar(PaginationDTO pageDto);

        List<CarGetDTO> FilterCar(CarFilterDTO filter);
    }
}
