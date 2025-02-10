using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebFrontEnd.Controllers
{
    [RoutePrefix("api")]
    public class DataController : ApiController
    {
        private readonly JobService jobService = new JobService();
        private readonly DashService dashService = new DashService();
        private readonly StageService stageService = new StageService();

        [HttpGet]
        [Route("jobs")]
        public IHttpActionResult GetJobs()
        {
            try
            {
                var jobs = jobService.GetAPIJobs();
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("dashes")]
        public IHttpActionResult GetDashes()
        {
            try
            {
                var dashes = dashService.GetAPIDashes();
                return Ok(dashes);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("stages")]
        public IHttpActionResult GetStages()
        {
            try
            {
                var stages = stageService.GetAPIStages();
                return Ok(stages);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}