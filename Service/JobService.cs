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
    public class JobService
    {
        private readonly JobRepo repo;

        public JobService()
        {
            repo = new JobRepo();
        }

        public bool CreateJob(Job info)
        {
            return repo.CreateJob(info);
        }

        public bool UpdateJob(Job info)
        {
            return repo.UpdateJob(info);
        }

        public Job GetJob(int jobID)
        {
            return repo.GetJob(jobID);
        }

        public List<Job> GetJobs()
        {
            return repo.GetJobs();
        }

        public List<Job> GetAPIJobs()
        {
            return repo.GetAPIJobs();
        }

        public bool HoldJob(Job info)
        {
            return repo.HoldJob(info);
        }

        public bool ReleaseJobHold(int jobID)
        {
            return repo.ReleaseJobHold(jobID);
        }

        public bool CompleteJob(int jobID)
        {
            return repo.CompleteJob(jobID);
        }
    }
}
