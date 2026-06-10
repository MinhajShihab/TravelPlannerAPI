using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using BIL.Services;
using BIL.DTOs;

namespace TravelPlannerAPI.Controllers
{
    [RoutePrefix("api/user")]
    public class UserController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = UserService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id:int}")]
        public HttpResponseMessage Get(int id)
        {
            var data = UserService.Get(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "User not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create([FromBody] dynamic d)
        {
            try
            {
                string uname = d.Uname;
                string pass = d.Pass;
                string role = d.Role ?? "User";

                var i = UserService.Create(uname, pass, role);
                return Request.CreateResponse(i ? HttpStatusCode.OK : HttpStatusCode.BadRequest,i);
            }
            catch
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid");
            }
        }
    }
}
