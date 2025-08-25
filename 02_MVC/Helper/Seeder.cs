using _02_MVC.Models;

namespace _02_MVC.Helper
{
    public static class Seeder
    {
        public static List<Car> GetCars()
        {
            return new List<Car>() 
            {
                new Car(1, "BMW X5", "Black", 2020, 30000),
                new Car(2, "Audi A6", "White", 2019, 35000),
                new Car(3, "Mercedes C-Class", "Blue", 2021, 40000),
                new Car(4, "Toyota Camry", "Red", 2018, 25000),
                new Car(5, "Honda Accord", "Green", 2022, 28000),
                new Car(6, "Ford Mustang", "Yellow", 2021, 45000),
                new Car(7, "Chevrolet Malibu", "Silver", 2019, 32000),
                new Car(8, "Nissan Altima", "Gray", 2020, 27000),
                new Car(9, "Volkswagen Passat", "Blue", 2018, 33000),
                new Car(10, "Subaru Outback", "Brown", 2022, 29000)
            };
        }
    }
}
