using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discar_InheritanceWithProperties
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Neo Discar
            //BSIT
            //Exercise 7: Inheritance with Properties

            Console.WriteLine("Student Information System \n");

            // Instantiate RegularStudent object and set properties
            RegularStudent regularStudent = new RegularStudent();
            regularStudent.Name = "John Qupal";
            regularStudent.Program = "Computer Science";
            regularStudent.Section = "CS-3A";

            // Instantiate IrregularStudent object and set properties
            IrregularStudent irregularStudent = new IrregularStudent();
            irregularStudent.Name = "Boby D. Mapigilan";
            irregularStudent.Program = "Information Technology";
            irregularStudent.UnitsEnrolled = 15;

            // Display information for Regular Student
            Console.WriteLine("REGULAR STUDENT:");
            regularStudent.BasicInfo();
            regularStudent.SectionEnrolled();

            Console.WriteLine("\n");

            // Display information for Irregular Student
            Console.WriteLine("IRREGULAR STUDENT:");
            irregularStudent.BasicInfo();
            irregularStudent.EnrolledSemUnits();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
