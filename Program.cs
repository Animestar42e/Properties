using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properties
{
    internal class Program
    {
        static void Main(string[] args)
        {// This code creates an instance of the Car class and initializes its properties using object initializer syntax. The Make property is set to "BMW" and the Mode1 property is set to "Mustang". Then, it prints the values of the Make and Mode1 properties to the console. The same process is repeated for another Car instance with different values. Finally, a third Car instance is created without initializing its properties, and the default values (null) are printed to the console.
            Car car = new Car
            {
                Make = "BMW",// The Make property of the car object is set to "BMW".
                Mode1 = "Mustang"// The Mode1 property of the car object is set to "Mustang".
            };

            Console.WriteLine($"Make: {car.Make}, Mode1: {car.Mode1}");
            // This line prints the values of the Make and Mode1 properties of the car object to the console. The output will be: "Make: BMW, Mode1: Mustang".
            Car car2 = new Car
            {
                Make = "Audi",
                Mode1 = "A4"
            };
            // This code creates another instance of the Car class named car2 and initializes its properties using object initializer syntax. The Make property is set to "Audi" and the Mode1 property is set to "A4". Then, it prints the values of the Make and Mode1 properties of car2 to the console. The output will be: "Make: Audi, Mode1: A4".
            Console.WriteLine($"Make: {car2.Make}, Mode1: {car2.Mode1}");
            // This line prints the values of the Make and Mode1 properties of the car2 object to the console. The output will be: "Make: Audi, Mode1: A4".
            Car car3 = new Car();
            Console.WriteLine($"Make: {car3.Make}, Mode1: {car3.Mode1}");// This code creates a third instance of the Car class named car3 without initializing its properties. Then, it prints the values of the Make and Mode1 properties of car3 to the console. Since the properties were not initialized, their default values (null) will be printed. The output will be: "Make: , Mode1: ".
        }
    }
}
