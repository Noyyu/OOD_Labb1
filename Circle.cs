using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Labb_1
{
    internal class Circle
    {
        float Radious { get; set; }

        public Circle(float radious)
        {
            Radious = radious;
        }

        public double GetArea()
        {
            return Math.PI * Radious * Radious;
        }
    }
}