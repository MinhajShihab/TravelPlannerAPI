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

    [RoutePrefix("api/trip")]
    public class TripController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = TripService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id:int}")]
        public HttpResponseMessage Get(int id)
        {
            var dto = TripService.Get(id);
            if (dto == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Trip not found");
            return Request.CreateResponse(HttpStatusCode.OK, dto);
        }

        [HttpPost]
        [Route("create")]
        [Logged]
        public HttpResponseMessage Create([FromBody] TripDTO dto)
        {
            if (dto == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
            var ok = TripService.Create(dto);
            return Request.CreateResponse(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest, ok);
        }

        [HttpPut]
        [Route("update")]
        [Logged]
        public HttpResponseMessage Update([FromBody] TripDTO dto)
        {
            if (dto == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
            var ok = TripService.Update(dto);
            return Request.CreateResponse(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest, ok);
        }

        [HttpDelete]
        [Route("delete/{id:int}")]
        [Logged]
        public HttpResponseMessage Delete(int id)
        {
            var ok = TripService.Delete(id);
            return Request.CreateResponse(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest, ok);
        }

        [HttpGet]
        [Route("search/{keyword}")]
        public HttpResponseMessage Search(string keyword)
        {
            var data = TripService.Search(keyword ?? string.Empty);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("upcoming")]
        public HttpResponseMessage Upcoming()
        {
            var data = TripService.UpcomingTrips();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
