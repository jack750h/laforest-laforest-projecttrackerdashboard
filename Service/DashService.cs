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
    public class DashService
    {
        private readonly DashRepo repo;

        public DashService()
        {
            repo = new DashRepo();
        }

        public bool CreateDash(Dash info)
        {
            return repo.CreateDash(info);
        }

        public bool UpdateDash(Dash info)
        {
            return repo.UpdateDash(info);
        }

        public bool DeleteDash(int dashID)
        {
            return repo.DeleteDash(dashID);
        }

        public Dash GetDash(int dashID)
        {
            return repo.GetDash(dashID);
        }

        public List<Dash> GetDashesByJob(int jobID)
        {
            return repo.GetDashesByJob(jobID);
        }

        public List<Dash> GetAPIDashes()
        {
            return repo.GetAPIDashes();
        }

        public bool HoldDash(Dash info)
        {
            return repo.HoldDash(info);
        }

        public bool ReleaseDashHold(int dashID)
        {
            return repo.ReleaseDashHold(dashID);
        }

        public bool CompleteDash(int dashID)
        {
            return repo.CompleteDash(dashID);
        }
    }
}
