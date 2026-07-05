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
            if (empList.Exists(x => string.Equals(x.Name, emp.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("name already exists");
            }
            empList.Add(emp);
        }

        public static void UpdateEmployeeList(Employee emp)
        {
            if (empList.Exists(x => x.EmployeeID != emp.EmployeeID && string.Equals(x.Name, emp.Name, StringComparison.OrdinalIgnoreCase)))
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
    }
}