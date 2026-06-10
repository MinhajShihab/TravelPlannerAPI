using BIL.DTOs;
using BIL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using TravelPlannerAPI.Auth;

namespace TravelPlannerAPI.Controllers
{
    [RoutePrefix("api/activity")]
    public class ActivityController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = ActivityService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id:int}")]
        public HttpResponseMessage Get(int id)
        {
            var dto = ActivityService.Get(id);
            if (dto == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Activity not found");
            return Request.CreateResponse(HttpStatusCode.OK, dto);
        }

        [HttpPost]
        [Route("create")]
        [Logged]
        public HttpResponseMessage Create([FromBody] ActivityDTO dto)
        {
            if (dto == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
            var ok = ActivityService.Create(dto);

            return Request.CreateResponse(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest, ok);
        }

        [HttpPut]
        [Route("update")]
        [Logged]
        public HttpResponseMessage Update([FromBody] ActivityDTO dto)
        {
            if (dto == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
            var ok = ActivityService.Update(dto);
            return Request.CreateResponse(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest, ok);
        }

        [HttpDelete]
        [Route("delete/{id:int}")]
        [Logged]
        public HttpResponseMessage Delete(int id)
        {
            var ok = ActivityService.Delete(id);
            return Request.CreateResponse(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest, ok);
        }

        [HttpGet]
        [Route("totalcost/{tripId:int}")]
        public HttpResponseMessage TotalCost(int tripId)
        {
            var total = ActivityService.GetTotalCostByTrip(tripId);
            return Request.CreateResponse(HttpStatusCode.OK, new { TripId = tripId, TotalCost = total });
        }
    }
}
