using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class EmployeeService
    {
        private readonly EmployeeRepo repo;

        public EmployeeService()
        {
            repo = new EmployeeRepo();
        }

        public bool CreateEmployee(Employee info)
        {
            return repo.CreateEmployee(info);
        }

        public bool UpdateEmployee(Employee info)
        {
            return repo.UpdateEmployee(info);
        }

        public Employee GetEmployee(int employeeID)
        {
            return repo.GetEmployee(employeeID);
        }

        public List<Employee> GetEmployees()
        {
            return repo.GetEmployees();
        }

        public bool EnableDisableEmployee(int employeeID, int value)
        {
            return repo.EnableDisableEmployee(employeeID, value);
        }
    }
}
