namespace _02_MVC.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public int Year { get; set; }
        public double Price { get; set; }
        public Car(int id, string model, string color, int year, double price)
        {
            Id = id;
            Model = model;
            Color = color;
            Year = year;
            Price = price;
        }
    }
}
