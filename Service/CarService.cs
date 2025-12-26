using AutoMapper;
using Cars2.DbContexts;
using Cars2.DTOs.Car;
using Cars2.Exceptions;
using Cars2.IRepositories;
using Cars2.IServices;
using Cars2.Model;
using Cars2.Shared;
using Microsoft.EntityFrameworkCore;

namespace Cars2.Service;

public class CarService : ICarService
{
    private readonly AppDbContext _context;
    private readonly ICarRepository _carRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IMapper _mapper;

    public CarService(AppDbContext context,
                      ICarRepository carRepository,
                      ICompanyRepository companyRepository,
                      IMapper mapper)
    {
        _context = context;
        _carRepository = carRepository;
        _companyRepository = companyRepository;
        _mapper = mapper;
    }
    public CarGetDTO CreateCar(CarCreateDTO dto)
    {
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                var car = new Car
                {
                    CompanyId = dto.CompanyId,
                    CarName = dto.CarName,
                    Speed = dto.Speed,
                    Price = dto.Price
                };

                _context.Cars.Add(car);
                _context.SaveChanges();

                transaction.Commit();
                var result = _mapper.Map<CarGetDTO>(car);

                return result;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new Exception("Xatolik: " + ex.Message);
            }
        }
    }
    public CarGetDTO GetByIdCar(int id)
        {
            var car = _carRepository.GetById(id);
            return _mapper.Map<CarGetDTO>(car);
        }
        public List<CarGetDTO> GetAllCar()
        {
            var cars = _carRepository.CarGetAll();
            return _mapper.Map<List<CarGetDTO>>(cars);
        }
        public void DeleteCar(int id)
        {
            var car = _carRepository.GetById(id);
            if (car != null)
            {
            _carRepository.RemoveCar(car);
            }
        }
        public CarUpdateDTO UpdateCar(CarUpdateDTO carDto)
        {
            var car = _mapper.Map<Car>(carDto);
            var updatedCar = _carRepository.CarUpdate(car);
            return _mapper.Map<CarUpdateDTO>(updatedCar);
        }
        public GetPaginationDto<CarGetDTO> GetPaginationCar(PaginationDTO pageDto)
        {
            var carPage = _carRepository.PaginationCar(pageDto.OffSet, pageDto.Limit);
            var mappedItems = _mapper.Map<List<CarGetDTO>>(carPage.Items);

            return new GetPaginationDto<CarGetDTO>()
            {
                Count = carPage.Count,
                Items = mappedItems,
                PageNumber = carPage.PageNumber,
                PageSize = carPage.PageSize
            };
        }
        public List<CarGetDTO> FilterCar(CarFilterDTO filter)
        {
            var cars = _carRepository.CarGetAll();
            if (!string.IsNullOrEmpty(filter.CarName))
            {
                cars = cars.FindAll(c => c.CarName.Contains(filter.CarName));
            }
            return _mapper.Map<List<CarGetDTO>>(cars);
        }
     }
