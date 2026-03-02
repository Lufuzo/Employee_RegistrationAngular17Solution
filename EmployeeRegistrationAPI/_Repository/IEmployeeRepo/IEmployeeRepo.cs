using _Entinties.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _Repository
{
    public interface IEmployeeRepo
    {
        IEnumerable<Employee> GetAll();
        Employee GetById(int id);
        void Create(Employee emp);
        void Update(int id, Employee emp);
        void Delete(int id);
     
    }
}
