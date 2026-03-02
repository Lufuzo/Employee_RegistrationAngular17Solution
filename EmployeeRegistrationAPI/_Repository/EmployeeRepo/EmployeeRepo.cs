using _Domain;
using _Entinties.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _Repository
{
   
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly ApplicationDbContext _db;

        public EmployeeRepo(ApplicationDbContext db)
        {
            _db = db;
        }
        public Employee GetById(int id)
        {
            return _db.Employees.FirstOrDefault(r => r.empId == id);
        }
        public IEnumerable<Employee> GetAll()
        {
            return _db.Employees.ToList();
        }
        public void Update(int id, Employee emp)
        {
            var existing = _db.Employees.FirstOrDefault(r => r.empId == id);
            if (existing != null)
            {
                existing.FirstName = emp.FirstName;
                existing.LastName = emp.LastName;
                existing.Email = emp.Email;
                existing.Phone = emp.Phone;
                existing.JobTitle = emp.JobTitle;
                existing.Department = emp.Department;
                existing.Salary = emp.Salary;


                _db.SaveChanges();
            }
        }
        public void Create(Employee record)
        {
            _db.Employees.Add(record);
            _db.SaveChanges();
        }
        public void Delete(int id)
        {
            var recipe = _db.Employees.FirstOrDefault(r => r.empId == id);
            if (recipe != null)
            {
                _db.Employees.Remove(recipe);
                _db.SaveChanges();
            }
        }
    }
}
