using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// This code is part of the Properties namespace, which contains classes related to properties in C#.
namespace Properties
{
    internal class Car
    {// This is a private field named mode1, which is of type string. It is used to store the value of the Mode1 property.
        private string mode1;

        //  This is a public property named Mode1, which has a getter and a setter. The getter returns the value of the mode1 field, and the setter assigns a new value to the mode1 field.

        public string Mode1
        {// The get accessor returns the value of the mode1 field, allowing external code to read the value of Mode1.
            get { return mode1; }
            set { mode1 = value; }
        }


        //  This is an auto-implemented property named Make, which has a getter and a setter. The compiler will automatically generate a private backing field for this property, so you don't need to declare it explicitly. The getter and setter allow you to read and write the value of the Make property.
        public string Make { get; set; }
        //  This is a constructor for the Car class, which takes two parameters: mode1 and make. The constructor initializes the Mode1 property with the value of the mode1 parameter and the Make property with the value of the make parameter.
    }
}
