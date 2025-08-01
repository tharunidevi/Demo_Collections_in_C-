using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Demo_Collection_in_C
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Getting started with collections in C#
            //Types of collections in C#
            //1. Arrays
            //2. Lists: it can be used tos tore a collections of objects, similar to arrays but with dynamic size
            //Dictionaries: it can store key-value pair 

            List<string> names = new List<string> { "A", "B", "C" };
            Dictionary<string, int> ageDictionary = new Dictionary<string, int>
            {
                {"A", 1 },
                { "B", 2 },
                { "C", 3 },
            };
            HashSet<int> uniqueNumbers = new HashSet<int> { 1, 2, 3, 4, 5 };
            List<string> employeeNames = new List<string>();
            employeeNames.Add("D");
            employeeNames.Add("E");
            employeeNames.Add("F");
            Console.WriteLine("employees name");
            foreach (var name in employeeNames)
            {
                Console.WriteLine($"{name}");
            }
            string searchName = "A";
            if (employeeNames.Contains(searchName))
            {
                Console.WriteLine($"\n{searchName} is found in the employee list");

            }
            else
            {
                Console.WriteLine($"\n{searchName} is found in the employee list");
            }
            employeeNames.Sort();
            Console.WriteLine("\nSorted Employee Name");
            foreach (var name in employeeNames)
            {
                Console.WriteLine(name);
            }
            int count = employeeNames.Count;
            Console.WriteLine($"\n Total no.of employees: {count}");
            employeeNames.Clear();
            Console.WriteLine($"\nTotal no.of employees {employeeNames.Count}");


            Console.WriteLine("\nUpdating Employee Names:");
            //Lets insert element in collection using input from user bases on int values ie salaries of an employee
            List<int> salaries = new List<int>();//Step 1: Creating a list to store employee salaries
            Console.WriteLine("\nEnter employee salaries (type 'done' to finish):");
            //reading salaries from user input

            //Step 2: Looping through the employee names to get salaries

            foreach (var name in employeeNames)
            {
                Console.Write($"Enter salary for {name}: ");
                string input = Console.ReadLine();
                if (input.ToLower() == "done")
                {
                    break; // Exit the loop if user types 'done'
                }
                if (int.TryParse(input, out int salary))//here tryparse is used to check if the input can be converted to an integer
                                                        //out int salary is used to store the converted integer value
                {
                    salaries.Add(salary); // Add the salary to the list
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid salary.");
                }
                Console.WriteLine(employeeNames.Count > 0 ? "Salaries entered successfully." : "No salaries entered.");
                //Showing the count of the collection
                Console.WriteLine($"Total number of salaries entered: {salaries.Count}");
                //Showing the salaries entered
                Console.WriteLine("\nSalaries Entered:");
                foreach (var mysalary in salaries)
                {
                    Console.WriteLine(mysalary);
                }
                //Showing the size of the collection in terms of memory
                Console.WriteLine(salaries.Capacity);// Capacity is the number of elements that the list can hold before it needs to resize by the logic 2^N
                //capacity is dynamically increased as elements are added to the list by doubling the current capacity by default (CLR)
                Console.WriteLine(salaries.Count);// Count is the number of elements that are currently in the list




            }


        }
    }
}