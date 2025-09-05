using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discar_InheritanceWithProperties
{
    //Neo Discar
    //BSIT
    //Exercise 7: Inheritance with Properties
     public class Student
    {
        public string Name { get; set; }
        public string Program { get; set; }

        // Method to display basic information
        public void BasicInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Program: {Program}");
        }
    }

    // Derived class - RegularStudent
    public class RegularStudent : Student
    {
        public string Section { get; set; }

        // Method to display section information
        public void SectionEnrolled()
        {
            Console.WriteLine($"Section: {Section}");
        }
    }

    // Derived class - IrregularStudent
    public class IrregularStudent : Student
    {
        public int UnitsEnrolled { get; set; }

        // Method to display enrolled units information
        public void EnrolledSemUnits()
        {
            Console.WriteLine($"Units Enrolled: {UnitsEnrolled}");
        }
    }
 } 
