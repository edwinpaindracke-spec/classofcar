using System;

namespace ClassOfCar
{
    // Base class
    class Vehicle
    {
        public string Brand;

        public virtual void Honk()
        {
            Console.WriteLine("Tuut tuut!");
        }
    }

    // Derived class
    class Car : Vehicle
    {
        public string ModelName;
        public string NumberPlate;
        public string NumberPlate1;
        public string Color;
        public string color1;

        // Constructor
        public Car(string brand, string modelName, string numberPlate, string numberPlate1, string color)

        {
            Brand = brand;
            ModelName = modelName;
            NumberPlate = numberPlate;
            NumberPlate = numberPlate1;
            Color = color;
            Color = color1;

        }


    }
}