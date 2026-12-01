using ConsoleAppColloc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ConsoleAppColloc
{
    public delegate int CarComparison(Car a, Car b);

    internal class CarFleet
    {
        public string Name { get; private set; }
        public List<Car> Cars { get; private set; }

        public CarFleet(string name)
        {
            Name = name;
            Cars = new List<Car>();
        }

        public void AddCar(Car car)
        {
            Cars.Add(car);
        }

        public override string ToString()
        {
            var sb = new StringBuilder();

            for (int i = 0; i < Cars.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {Cars[i]}");
            }

            return sb.ToString().TrimEnd();
        }

        private static int CompareByBrand(Car a, Car b)
        {
            return string.Compare(a.Brand, b.Brand);
        }

        private static int CompareByBodyTypeAndPower(Car a, Car b)
        {
            int byBody = a.BodyType.CompareTo(b.BodyType);
            if (byBody != 0)
                return byBody;
            return a.EnginePower.CompareTo(b.EnginePower);
        }

        private static int CompareByMaxSpeed(Car a, Car b)
        {
            return b.MaxSpeed.CompareTo(a.MaxSpeed);
        }

        private static int CompareByBodyTypeAndBrand(Car a, Car b)
        {
            int byBody = a.BodyType.CompareTo(b.BodyType);
            if (byBody != 0)
                return byBody;
            return string.Compare(a.Brand, b.Brand, StringComparison.Ordinal);
        }

        public void Sort()
        {
            Sort(new CarComparison(CompareByBrand));
        }

        public void SortByBodyTypeAndPower()
        {
            Sort(new CarComparison(CompareByBodyTypeAndPower));
        }

        public void SortByMaxSpeedDescending()
        {
            Sort(new CarComparison(CompareByMaxSpeed));
        }

        public void SortByBodyTypeAndBrand()
        {
            Sort(new CarComparison(CompareByBodyTypeAndBrand));
        }

        public void Sort(CarComparison comparison)
        {
            for (int i = 0; i < Cars.Count - 1; i++)
            {
                for (int j = 0; j < Cars.Count - 1 - i; j++)
                {
                    if (comparison(Cars[j], Cars[j + 1]) > 0)
                    {
                        Car temp = Cars[j];
                        Cars[j] = Cars[j + 1];
                        Cars[j + 1] = temp;
                    }
                }
            }
        }
    }
}
