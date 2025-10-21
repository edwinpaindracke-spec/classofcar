using MyApplication;
using System;
using System.Drawing;
using System.Reflection;

namespace MyApplication
{
   class Vehicle  // Base class

    {

        public string Brand = "Ford";  // Vehicle field
        public string Brand1 = "Bmw";
        

        public virtual void honk()
        {
            Console.WriteLine("tuut tuut");
        
        }

    }
    
}
// Derived class
 class Car : Vehicle
{

    public Car(string v, string v1, string v2, string v3)
    {
    }

     

    public sealed override void honk() {}

    public string modelName = "Mustang";
    public string modelName1 = "X325";
   

    public string color = "Blue Ford Mustang";
    public string color1 = "White Bmw X325";
   

    public string NumberPlate = "ABC 123 GP";
    public string NumberPlate1 = "XYZ 456 GP";


    internal string numberPlate = "ABC 123 GP";
    internal string numberPlate1 = "XYZ 456 GP";
    public string Color { get; internal set; }
    
}



