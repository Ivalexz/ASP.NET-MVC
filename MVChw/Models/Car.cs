namespace MVChw.Models;

public class Car
{
    public int Id { get; set; }
    public string VIN { get; set; } 
    
    public string Model { get; set; }
    public string Manufacturer { get; set; }
    public int Year { get; set; }
    public string Color { get; set; }
    public decimal Price { get; set; }
    
    public string Engine { get; set; }
    public int Kilometrage { get; set; }
    public string FuelType { get; set; }
    public int Horsepower { get; set; }
    public string Transmission { get; set; }
    public bool IsUsed { get; set; }
    public int CountOfSeats { get; set; }
}