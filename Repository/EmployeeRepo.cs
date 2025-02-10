using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class EmployeeRepo
    {
        private readonly DataAccess db;

        public EmployeeRepo()
        {
            db = new DataAccess();
        }

        public bool CreateEmployee(Employee info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@FirstName", SqlDbType.VarChar, 100, info.FirstName, ParameterDirection.Input),
                new ParmStruct("@LastName", SqlDbType.VarChar, 100, info.LastName, ParameterDirection.Input),
                new ParmStruct("@CardNumber", SqlDbType.Int, 0, info.CardNumber, ParameterDirection.Input)
            };

            return db.SendData("spCreateEmployee", parms) > 0;
        }

        public bool UpdateEmployee(Employee info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@EmployeeID", SqlDbType.Int, 0, info.EmployeeID, ParameterDirection.Input),
                new ParmStruct("@FirstName", SqlDbType.VarChar, 100, info.FirstName, ParameterDirection.Input),
                new ParmStruct("@LastName", SqlDbType.VarChar, 100, info.LastName, ParameterDirection.Input),
                new ParmStruct("@CardNumber", SqlDbType.Int, 0, info.CardNumber, ParameterDirection.Input)
            };

            return db.SendData("spUpdateEmployee", parms) > 0;
        }

        public Employee GetEmployee(int employeeID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@EmployeeID", SqlDbType.Int, 0, employeeID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetEmployee", parms);

            return PopulateEmployeeObj(dt.Rows[0]);
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> info = new List<Employee>();

            DataTable dt = db.GetData("spGetEmployees");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateEmployeeObj(row));
            }

            return info;
        }

        public bool EnableDisableEmployee(int employeeID, int value)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@EmployeeID", SqlDbType.Int, 0, employeeID, ParameterDirection.Input),
                new ParmStruct("@Value", SqlDbType.Int, 0, value, ParameterDirection.Input)
            };

            return db.SendData("spEnableDisableEmployee", parms) > 0;
        }

        private static Employee PopulateEmployeeObj(DataRow row)
        {
            return new Employee
            {
                EmployeeID = Convert.ToInt32(row["EmployeeID"]),
                FirstName = row["FirstName"].ToString(),
                LastName = row["LastName"].ToString(),
                FullName = row["FullName"].ToString(),
                CardNumber = Convert.ToInt32(row["CardNumber"]),
                Enabled = Convert.ToBoolean(row["Enabled"])
            };
        }
    }
}
