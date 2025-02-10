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
    public class DashRepo
    {
        private readonly DataAccess db;

        public DashRepo()
        {
            db = new DataAccess();
        }

        public bool CreateDash(Dash info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@JobID", SqlDbType.Int, 0, info.JobID, ParameterDirection.Input),
                new ParmStruct("@DashName", SqlDbType.VarChar, 100, info.DashName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.Text, 0, info.Description, ParameterDirection.Input)
            };

            return db.SendData("spCreateDash", parms) > 0;
        }

        public bool UpdateDash(Dash info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DashID", SqlDbType.Int, 0, info.DashID, ParameterDirection.Input),
                new ParmStruct("@DashName", SqlDbType.VarChar, 100, info.DashName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.Text, 0, info.Description, ParameterDirection.Input)
            };

            return db.SendData("spUpdateDash", parms) > 0;
        }

        public bool DeleteDash(int dashID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DashID", SqlDbType.Int, 0, dashID, ParameterDirection.Input)
            };

            return db.SendData("spDeleteDash", parms) > 0;
        }

        public Dash GetDash(int dashID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DashID", SqlDbType.Int, 0, dashID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDash", parms);

            return PopulateDashObj(dt.Rows[0]);
        }

        public List<Dash> GetDashesByJob(int jobID)
        {
            List<Dash> info = new List<Dash>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@JobID", SqlDbType.Int, 0, jobID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDashesByJob", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        PopulateDashObj(row)
                    );
            }

            return info;
        }

        public List<Dash> GetAPIDashes()
        {
            List<Dash> info = new List<Dash>();

            DataTable dt = db.GetData("spGetAPIDashes");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        PopulateDashObj(row)
                    );
            }

            return info;
        }

        public bool HoldDash(Dash info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DashID", SqlDbType.Int, 0, info.DashID, ParameterDirection.Input),
                new ParmStruct("@HoldReason", SqlDbType.VarChar, 255, info.HoldReason, ParameterDirection.Input)
            };

            return db.SendData("spHoldDash", parms) > 0;
        }

        public bool ReleaseDashHold(int dashID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DashID", SqlDbType.Int, 0, dashID, ParameterDirection.Input)
            };

            return db.SendData("spReleaseDashHold", parms) > 0;
        }

        public bool CompleteDash(int dashID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DashID", SqlDbType.Int, 0, dashID, ParameterDirection.Input)
            };

            return db.SendData("spCompleteDash", parms) > 0;
        }

        private static Dash PopulateDashObj(DataRow row)
        {
            Dash info = new Dash
            {
                DashID = Convert.ToInt32(row["DashID"]),
                JobID = Convert.ToInt32(row["JobID"]),
                DashName = row["DashName"].ToString(),
                Description = row["Description"].ToString(),
                CreationDate = Convert.ToDateTime(row["CreationDate"]),
                StatusID = Convert.ToInt32(row["StatusID"]),
                HoldReason = row["HoldReason"].ToString()
            };

            if (row.IsNull("HoldDate"))
                info.HoldDate = null;
            else
                info.HoldDate = Convert.ToDateTime(row["HoldDate"]);

            if (row.IsNull("CompletionDate"))
                info.CompletionDate = null;
            else
                info.CompletionDate = Convert.ToDateTime(row["CompletionDate"]);

            return info;
        }
    }
}
