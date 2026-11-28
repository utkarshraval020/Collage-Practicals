using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePayrollSystem
{
    public class Employee
    {
        public int ID;
        public string Name;
        public int BasicSalary;
        public double NetSalary;
        public string EmployeeType;

        public Employee()
        {
            Console.WriteLine("\n\n\n=======================\nEmployee Payroll System\n=======================\n");
        }

        public void AcceptDetails()
        {
            Console.Write("Enter Employee ID: ");
            ID = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name: ");
            Name = Console.ReadLine();

            Console.Write("Enter Basic Salary: ");
            BasicSalary = Convert.ToInt32(Console.ReadLine());
        }

        public void DisplayDetails()
        {
            Console.WriteLine("\n\n\nEmployee ID: " + ID);
            Console.WriteLine("Employee Name: " + Name);
            Console.WriteLine("Basic Salary: " + BasicSalary);
            Console.WriteLine("Employee Type: " + EmployeeType);
            Console.WriteLine("Net Salary: " + NetSalary);
        }

        public virtual void CalculateSalary()
        {
        }
    }

    public class FullTime : Employee
    {
        public override void CalculateSalary()
        {
            double HRA = BasicSalary * 0.20;
            double DA = BasicSalary * 0.10;
            NetSalary = BasicSalary + HRA + DA;
        }
    }

    public class PartTime : Employee
    {
        public override void CalculateSalary()
        {
            NetSalary = BasicSalary;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;

            Console.WriteLine("Select Employee Type\n");
            Console.WriteLine("1.. Full-Time Employee\n");
            Console.WriteLine("2.. Part-Time Employee\n");

            Console.Write("Enter Your Choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            Employee e = null;

            if (choice == 1)
            {
                e = new FullTime();
                e.EmployeeType = "Full-Time";
            }
            else if (choice == 2)
            {
                e = new PartTime();
                e.EmployeeType = "Part-Time";
            }
            else
            {
                Console.WriteLine("Invalid Choice");
            }

            e.AcceptDetails();
            e.CalculateSalary();
            e.DisplayDetails();
        }
    }
}