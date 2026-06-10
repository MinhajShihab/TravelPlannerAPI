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
    [RoutePrefix("api/itinerary")]
    public class ItineraryController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = ItineraryService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
        [HttpGet]
        [Route("{id:int}")]
        
        public HttpResponseMessage Get(int id)
        {
            var dto = ItineraryService.Get(id);
            if (dto == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Itinerary not found");
            return Request.CreateResponse(HttpStatusCode.OK, dto);
        }

        [HttpGet]
        [Route("trip/{tripId:int}")]
        public HttpResponseMessage GetByTrip(int tripId)
        {
            var data = ItineraryService.GetByTrip(tripId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }


        [HttpPost]
        [Route("create")]
        [Logged]
        public HttpResponseMessage Create([FromBody] ItineraryDTO dto)
        {
            if (dto == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
            var ok = ItineraryService.Create(dto);
            return Request.CreateResponse(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest, ok);
        }

        [HttpPut]
        [Route("update")]
        [Logged]
        public HttpResponseMessage Update([FromBody] ItineraryDTO dto)
        {
            if (dto == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
            var ok = ItineraryService.Update(dto);
            return Request.CreateResponse(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest, ok);
        }

        [HttpDelete]
        [Route("delete/{id:int}")]
        [Logged]
        public HttpResponseMessage Delete(int id)
        {
            var ok = ItineraryService.Delete(id);
            return Request.CreateResponse(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest, ok);
        }

        [HttpGet]
        [Route("summary/{tripId:int}")]
        public HttpResponseMessage Summary(int tripId)
        {
            var s = ItineraryService.GetDailySummary(tripId);
            return Request.CreateResponse(HttpStatusCode.OK, s);
        }
    }
}
