using Domain.Models;

namespace Domain.Interfaces;

public interface ICarRepository
{
    Task Add(Car car);
    Task Update(Car car);
    Task Delete(int id);
    Task<Car> GetById(int id);
    Task<List<Car>> GetAll();
}
