namespace Domain.Models;

public class Car
{
    public int Id{get;set;}
    public Decimal Price{get;set;}
    public string Name{get;set;}=null!;
    public string Model{get;set;}=null!;
    public DateTime Year{get;set;}
}
