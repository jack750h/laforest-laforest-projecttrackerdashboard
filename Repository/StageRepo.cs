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
    public class StageRepo
    {
        private readonly DataAccess db;

        public StageRepo()
        {
            db = new DataAccess();
        }

        public bool CreateStage(WorkStage info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DashID", SqlDbType.Int, 0, info.DashID, ParameterDirection.Input),
                new ParmStruct("@StageName", SqlDbType.VarChar, 100, info.StageName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.Text, 0, info.Description, ParameterDirection.Input)
            };

            return db.SendData("spCreateWorkStage", parms) > 0;
        }

        public bool UpdateStage(WorkStage info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StageID", SqlDbType.Int, 0, info.StageID, ParameterDirection.Input),
                new ParmStruct("@StageName", SqlDbType.VarChar, 100, info.StageName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.Text, 0, info.Description, ParameterDirection.Input)
            };

            return db.SendData("spUpdateWorkStage", parms) > 0;
        }

        public bool DeleteWorkStage(int stageID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StageID", SqlDbType.Int, 0, stageID, ParameterDirection.Input)
            };

            return db.SendData("spDeleteWorkStage", parms) > 0;
        }

        public WorkStage GetWorkStage(int stageID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StageID", SqlDbType.Int, 0, stageID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetWorkStage", parms);

            return PopulateWorkStageObj(dt.Rows[0]);
        }

        public List<WorkStage> GetWorkStagesByDash(int dashID)
        {
            List<WorkStage> info = new List<WorkStage>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DashID", SqlDbType.Int, 0, dashID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetWorkStagesByDash", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        PopulateWorkStageObj(row)
                    );
            }

            return info;
        }

        public List<WorkStage> GetAPIStages()
        {
            List<WorkStage> info = new List<WorkStage>();

            DataTable dt = db.GetData("spGetAPIStages");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        PopulateWorkStageObj(row)
                    );
            }

            return info;
        }

        public bool HoldWorkStage(WorkStage info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StageID", SqlDbType.Int, 0, info.StageID, ParameterDirection.Input),
                new ParmStruct("@HoldReason", SqlDbType.VarChar, 255, info.HoldReason, ParameterDirection.Input)
            };

            return db.SendData("spHoldWorkStage", parms) > 0;
        }

        public bool ReleaseWorkStageHold(int stageID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StageID", SqlDbType.Int, 0, stageID, ParameterDirection.Input)
            };

            return db.SendData("spReleaseWorkStageHold", parms) > 0;
        }

        public bool CompleteWorkStage(int stageID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StageID", SqlDbType.Int, 0, stageID, ParameterDirection.Input)
            };

            return db.SendData("spCompleteWorkStage", parms) > 0;
        }

        private static WorkStage PopulateWorkStageObj(DataRow row)
        {
            WorkStage info = new WorkStage
            {
                StageID = Convert.ToInt32(row["StageID"]),
                DashID = Convert.ToInt32(row["DashID"]),
                StageName = row["StageName"].ToString(),
                Description = row["Description"].ToString(),
                StatusID = Convert.ToInt32(row["StatusID"]),
                HoldReason = row["HoldReason"].ToString()
            };

            if (row.IsNull("HoldDate"))
                info.HoldDate = null;
            else
                info.HoldDate = Convert.ToDateTime(row["HoldDate"]);

            if (row.IsNull("StartDate"))
                info.StartDate = null;
            else
                info.StartDate = Convert.ToDateTime(row["StartDate"]);

            if (row.IsNull("CompletionDate"))
                info.CompletionDate = null;
            else
                info.CompletionDate = Convert.ToDateTime(row["CompletionDate"]);

            return info;
        }
    }
}
