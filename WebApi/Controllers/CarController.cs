
using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;
using Domain.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarController : ControllerBase
{
    private readonly ICarRepository _repository;

    public CarController(ICarRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var cars = await _repository.GetAll();

        return Ok(cars);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var car = await _repository.GetById(id);

        if (car == null)
        {
            return NotFound("Car not found");
        }

        return Ok(car);
    }

    [HttpPost]
    public async Task<IActionResult> Post(Car car)
    {
        await _repository.Add(car);

        return Ok("Car added successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var car = await _repository.GetById(id);

        if (car == null)
        {
            return NotFound("Car not found");
        }

        await _repository.Delete(id);

        return Ok("Car deleted successfully");
    }
    [HttpPut]
    public async Task<IActionResult> UpdateCarAsync(Car car)
    {
        await _repository.Update(car);
        return Ok();
    }
}
