using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

[Table("Car")]
public class Car
{
    public int Id { get; set; }
    public ICollection<Part> Parts { get; set; } = new List<Part>();
}

public class Part
{
    public string Name { get; set; }
    public string Color { get; set; }
}

public class CarContext : DbContext
{
    public DbSet<Car> Cars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.LogTo(Console.WriteLine);

        // Replace with your Azure SQL connection string
        optionsBuilder.UseSqlServer("<connection string>");

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Car>(entity =>
        {
            entity.OwnsMany(c => c.Parts, navigationBuilder =>
            {
                navigationBuilder.ToJson(); // Store Parts as JSON
            });
        });
    }
}

public class Program
{
    public static void Main()
    {
        using (var context = new CarContext())
        {
            context.Database.EnsureCreated(); // Ensure DB and table exist

            Console.WriteLine("Creating cars...");
            var newCar = new Car
            {
                Parts = new List<Part>
                {
                    new() { Name = "Engine", Color = "Black" },
                    new() { Name = "Wheel", Color = "Silver" }
                }
            };

            context.Cars.Add(newCar);
            context.SaveChanges();
            Console.WriteLine("Cars created.");

            Console.WriteLine("Updating two properties on Car.Part[Engine]");

            var car = context.Cars.First(c => c.Id == 1);
            var part1 = car.Parts.First(p => p.Name == "Engine");

            part1.Color = "Blue";
            part1.Name = "Door";

            context.SaveChanges();

            Console.WriteLine("Updating one property on Car.Part[Wheel]");

            var part2 = car.Parts.First(p => p.Name == "Wheel");

            part2.Color = "Red";

            context.SaveChanges();
        }
    }
}
