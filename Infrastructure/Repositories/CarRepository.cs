using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class CarRepository : ICarRepository
{
    public async Task Add(Car car)
    {
        using var con = Database.Connection();
        con.Open();
        var s = "insert into Cars (Price,Name,Model,Year) values (@Price,@Name,@Model,@Year)";
        await con.ExecuteAsync(s,car);
    }

    public async Task Delete(int id)
    {
        using var con = Database.Connection();
        con.Open();
        var s = "Delete from Cars where Id=@id";
        await con.ExecuteAsync(s,new {id});
    }

    public async Task<List<Car>> GetAll()
    {
        using var conn = Database.Connection();
        conn.Open();
        var s="select * from Cars";
        var b = await conn.QueryAsync<Car>(s);
        return b.ToList();
    }

    public async Task<Car> GetById(int id)
    {
        using var conn = Database.Connection();
        conn.Open();
        var s = "select * from Cars where Id=@id";
        var b = await conn.QueryFirstOrDefaultAsync<Car>(s, new{id});
        return b;
    }

    public async Task Update(Car car)
    {
        using var con = Database.Connection();
        con.Open();
        var s= "update cars set Price = @price, Name = @name, Model = @model, Year = @year WHERE Id = @id";
        await con.ExecuteAsync(s,car);
    }

}
