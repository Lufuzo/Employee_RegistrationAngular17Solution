using _Entinties.Models;
using _Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepo;

        public EmployeeService(IEmployeeRepo employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        public Employee GetEmployeeById(int id)
        {
            return _employeeRepo.GetById(id);
        }

        public IEnumerable<Employee> GetAllEmployees()
        {

            return _employeeRepo.GetAll();
        }

        public void CreateEmployee(Employee employee)
        {
            _employeeRepo.Create(employee);
        }

        public void UpdateEmployee(int id, Employee employee)
        {
            _employeeRepo.Update(id, employee);
        }

        public void RemoveEmployee(int id)
        {
            _employeeRepo.Delete(id);
        }
    }
}
