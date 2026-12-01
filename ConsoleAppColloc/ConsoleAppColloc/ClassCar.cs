using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppColloc
{
    public enum BodyType
    {
        Sedan,        // седан
        StationWagon, // универсал
        Hatchback,    // хэтчбек
        Limousine,    // лимузин
        SUV           // внедорожник
    }

    public class Car
    {
        private static int instanceCounter = 0;

        public string Brand { get; private set; }
        public double MaxSpeed { get; private set; }
        public double EnginePower { get; private set; }
        public BodyType BodyType { get; private set; }

        public Car()
        {
            char brandLetter = (char)('A' + instanceCounter);
            instanceCounter++;

            Brand = brandLetter.ToString();
            MaxSpeed = 180;
            EnginePower = 120;
            BodyType = BodyType.Sedan;
        }

        public Car(string brand, int maxSpeed, int enginePower, BodyType bodyType)
        {
            Brand = brand;
            MaxSpeed = maxSpeed;
            EnginePower = enginePower;
            BodyType = bodyType;
        }

        public void Upgrade()
        {
            MaxSpeed = (int)Math.Round(MaxSpeed * 1.10);
            EnginePower = (int)Math.Round(EnginePower * 1.15);
        }

        public override string ToString()
        {
            return $"Марка: {Brand}, Кузов: {BodyType}, " +
                   $"Макс. скорость: {MaxSpeed} км/ч, Мощность: {EnginePower} л.с.";
        }
    }
}
