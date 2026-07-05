using MVC_CRUD_LIST.Models;
using System;
using System.Collections.Generic;

namespace MVC_CRUD_LIST.Repository
{
    public static class EmployeeList
    {
        static List<Employee> empList = null;
        static EmployeeList()
        {
            empList = new List<Employee>(){            
            new Employee()
            {
                EmployeeID = 1,
                Name = "Salahuddin Ahmed",
                Age = 38,
                State = "Dhaka",
                Country = "Bangladesh"
            }
            };
        }

        public static List<Employee> SelectEmployeeList()
        {       
            return empList;
        }

        public static void InsertEmployeeList(Employee emp)
        {
            if (NameExists(emp.Name))
            {
                throw new Exception("name already exists");
            }

            empList.Add(emp);
        }

        public static void UpdateEmployeeList(Employee emp)
        {
            if (NameExists(emp.Name, emp.EmployeeID))
            {
                throw new Exception("name already exists");
            }

            Employee empUpdate = empList.Find(x => x.EmployeeID == emp.EmployeeID);
            empUpdate.Name = emp.Name;
            empUpdate.Age = emp.Age;
            empUpdate.State = emp.State;
            empUpdate.Country = emp.Country;
        }
        public static void DeleteEmployeeList(int id)
        {
            Employee empDelete = empList.Find(x => x.EmployeeID == id);
            empList.Remove(empDelete);
        }

        private static bool NameExists(string name, int? excludeEmployeeId = null)
        {
            return empList.Exists(x =>
                x.EmployeeID != excludeEmployeeId &&
                string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        }
    }
}