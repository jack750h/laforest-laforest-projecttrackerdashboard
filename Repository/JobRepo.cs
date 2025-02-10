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
    public class JobRepo
    {
        private readonly DataAccess db;

        public JobRepo()
        {
            db = new DataAccess();
        }

        public bool CreateJob(Job info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@JobName", SqlDbType.VarChar, 100, info.JobName, ParameterDirection.Input),
                new ParmStruct("@ClientName", SqlDbType.VarChar, 100, info.ClientName, ParameterDirection.Input)
            };

            return db.SendData("spCreateJob", parms) > 0;
        }

        public bool UpdateJob(Job info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@JobID", SqlDbType.Int, 0, info.JobID, ParameterDirection.Input),
                new ParmStruct("@JobName", SqlDbType.VarChar, 100, info.JobName, ParameterDirection.Input),
                new ParmStruct("@ClientName", SqlDbType.VarChar, 100, info.ClientName, ParameterDirection.Input)
            };

            return db.SendData("spUpdateJob", parms) > 0;
        }

        public Job GetJob(int jobID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@JobID", SqlDbType.Int, 0, jobID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetJob", parms);

            return PopulateJobObj(dt.Rows[0]);
        }

        public List<Job> GetJobs()
        {
            List<Job> info = new List<Job>();

            DataTable dt = db.GetData("spGetAllJobs");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        PopulateJobObj(row)
                    );
            }

            return info;
        }

        public List<Job> GetAPIJobs()
        {
            List<Job> info = new List<Job>();

            DataTable dt = db.GetData("spGetAPIJobs");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        PopulateJobObj(row)
                    );
            }

            return info;
        }

        public bool HoldJob(Job info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@JobID", SqlDbType.Int, 0, info.JobID, ParameterDirection.Input),
                new ParmStruct("@HoldReason", SqlDbType.VarChar, 255, info.HoldReason, ParameterDirection.Input)
            };

            return db.SendData("spHoldJob", parms) > 0;
        }

        public bool ReleaseJobHold(int jobID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@JobID", SqlDbType.Int, 0, jobID, ParameterDirection.Input)
            };

            return db.SendData("spReleaseJobHold", parms) > 0;
        }

        public bool CompleteJob(int jobID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@JobID", SqlDbType.Int, 0, jobID, ParameterDirection.Input)
            };

            return db.SendData("spCompleteJob", parms) > 0;
        }

        private static Job PopulateJobObj(DataRow row)
        {
            Job info = new Job
            {
                JobID = Convert.ToInt32(row["JobID"]),
                JobName = row["JobName"].ToString(),
                ClientName = row["ClientName"].ToString(),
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
