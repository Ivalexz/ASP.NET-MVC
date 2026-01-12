using Microsoft.AspNetCore.Mvc;
namespace MVChw.Controllers;
using MVChw.Models;

public class CarController : Controller
{
    public IActionResult Index()
    {
        var cars = new List<Car>
        {
           new Car { Id = 1, VIN = "123456", Model = "Civic", Manufacturer = "Honda", Year = 2020, Color = "Red", Price = 22000, Engine = "2.0L I4", Kilometrage = 15000, FuelType = "Gasoline", Horsepower = 158, Transmission = "Automatic", IsUsed = true, CountOfSeats = 5 },
           new Car { Id = 2, VIN = "789012", Model = "Model 3", Manufacturer = "Tesla", Year = 2021, Color = "White", Price = 35000, Engine = "Electric", Kilometrage = 5000, FuelType = "Electric", Horsepower = 283, Transmission = "Automatic", IsUsed = false, CountOfSeats = 5 },
           new Car { Id = 3, VIN = "345678", Model = "Mustang", Manufacturer = "Ford", Year = 2019, Color = "Blue", Price = 27000, Engine = "5.0L V8", Kilometrage = 20000, FuelType = "Gasoline", Horsepower = 450, Transmission = "Manual", IsUsed = true, CountOfSeats = 4 },
           new Car { Id = 4, VIN = "901234", Model = "Corolla", Manufacturer = "Toyota", Year = 2018, Color = "Gray", Price = 18000, Engine = "1.8L I4", Kilometrage = 30000, FuelType = "Gasoline", Horsepower = 132, Transmission = "Automatic", IsUsed = true, CountOfSeats = 5 },
           new Car { Id = 5, VIN = "567890", Model = "Caddy", Manufacturer = "Volkswagen", Year = 2008, Color = "Blue", Price = 30000, Engine = "1.9L TDI", Kilometrage = 280000, FuelType = "Diesel", Horsepower = 105, Transmission = "Manual", IsUsed = true, CountOfSeats = 7 }
        };

        return View(cars);
    }
}