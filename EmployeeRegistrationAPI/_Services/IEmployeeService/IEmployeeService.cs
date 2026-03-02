using _Entinties.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _Services
{
    public interface IEmployeeService
    {

        Employee GetEmployeeById(int id);
        IEnumerable<Employee> GetAllEmployees();
        void CreateEmployee(Employee employee);
        void UpdateEmployee(int id, Employee employee);
        void RemoveEmployee(int id);  

    }
}
