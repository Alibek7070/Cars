using Cars2.DbContexts;
using Cars2.IRepositories;
using Cars2.Model;
using Cars2.Shared;
using Microsoft.EntityFrameworkCore;

namespace Cars2.Repositories
{
    public class CarRepositories(AppDbContext context) : ICarRepository
    {
        public Car AddCar(Car car)
        {
            context.Cars.Add(car);
            context.SaveChanges();
            return car;
        }

        public Car GetById(int id)
        {
            var byid = context.Cars.Find(id);
            return byid;
        }

        public void RemoveCar(Car  car)
        {
            context.Cars.Remove(car);
            context.SaveChanges();
        }

        public List<Car> CarGetAll()
        {
            var Getall = context.Cars.ToList();
            return Getall;
        }

        public Car CarUpdate(Car car)
        {
            context.Cars.Update(car);
            context.SaveChanges();
            return car;
        }

        public GetPaginationDto<Car> PaginationCar(int? offset, int? limit)
        {
            var car = context.Cars
                .AsNoTracking()
                .OrderByDescending(d => d.Id)
                .AsQueryable();

            var count = car.Count();

            if (offset.HasValue)
            {
                car = car.Skip(offset.Value);
            }
            if (limit.HasValue)
            {
                car = car.Take(limit.Value);
            }

            int pageSize = limit ?? count;
            int pageNumber = 1;

            if (offset.HasValue && limit.HasValue && limit.Value > 0)
            {
                pageNumber = (offset.Value / limit.Value) + 1;
            }

            return new GetPaginationDto<Car>()
            {
                Count = count,
                Items = car.ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
