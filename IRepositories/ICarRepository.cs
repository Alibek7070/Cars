using Cars2.Model;
using Cars2.Shared;

namespace Cars2.IRepositories
{
    public interface ICarRepository
    {
        Car AddCar(Car car);
        Car GetById(int id);
        Car CarUpdate(Car car);
        void RemoveCar(Car car);
        List<Car> CarGetAll();
        GetPaginationDto<Car> PaginationCar(int? offset, int? limit);
    }
}
