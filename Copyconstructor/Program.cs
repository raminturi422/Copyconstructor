using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Copyconstructor
{
    internal class Program
    {
        class Employee
        {
            int eid;
            string ename;
            double esal;
            internal Employee(int id, string name, double sal)
            {
                eid = id;
                ename = name;
                esal = sal;
            }
            internal Employee(Employee emp)
            {
                eid = emp.eid;
                ename = emp.ename;
                esal = emp.esal;
            }
            internal void display()
            {
                Console.WriteLine("Employee ID: " + eid);
                Console.WriteLine("Employee Name: " + ename);
                Console.WriteLine("Employee Salary: " + esal);
            }
        }
        static void Main(string[] args)
        {
            Employee emp1 = new Employee(101, "ram", 25000);
            emp1.display();
            Employee emp2 = new Employee(emp1);
            emp2.display();
        }
    }
}
