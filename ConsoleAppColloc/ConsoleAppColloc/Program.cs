using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppColloc
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Car carA = new Car();
            Car carB = new Car();
            Car toyota = new Car("Toyota", 200, 150, BodyType.SUV);
            Car bmw = new Car("BMW", 240, 180, BodyType.Sedan);
            Car audi = new Car("Audi", 220, 170, BodyType.Hatchback);

            CarFleet fleet = new CarFleet("Городской автопарк");
            fleet.AddCar(carB);
            fleet.AddCar(toyota);
            fleet.AddCar(bmw);
            fleet.AddCar(carA);
            fleet.AddCar(audi);
            Console.WriteLine(fleet);

            fleet.Sort();
            Console.WriteLine();
            Console.WriteLine(fleet);
            fleet.SortByBodyTypeAndPower();
            Console.WriteLine();
            Console.WriteLine(fleet);
        }
    }
}
