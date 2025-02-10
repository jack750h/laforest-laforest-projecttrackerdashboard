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
    public class StageService
    {
        private readonly StageRepo repo;

        public StageService()
        {
            repo = new StageRepo();
        }

        public bool CreateStage(WorkStage info)
        {
            return repo.CreateStage(info);
        }

        public bool UpdateStage(WorkStage info)
        {
            return repo.UpdateStage(info);
        }

        public bool DeleteWorkStage(int stageID)
        {
            return repo.DeleteWorkStage(stageID);
        }

        public WorkStage GetWorkStage(int stageID)
        {
            return repo.GetWorkStage(stageID);
        }

        public List<WorkStage> GetWorkStagesByDash(int dashID)
        {
            return repo.GetWorkStagesByDash(dashID);
        }

        public List<WorkStage> GetAPIStages()
        {
            return repo.GetAPIStages();
        }

        public bool HoldWorkStage(WorkStage info)
        {
            return repo.HoldWorkStage(info);
        }

        public bool ReleaseWorkStageHold(int stageID)
        {
            return repo.ReleaseWorkStageHold(stageID);
        }

        public bool CompleteWorkStage(int stageID)
        {
            return repo.CompleteWorkStage(stageID);
        }
    }
}
