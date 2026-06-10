
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.UI.WebControls;
using BIL.DTOs;
using BIL.Services;


namespace TravelPlannerAPI.Controllers
{


    public class Login
    {
        public string Uname { get; set; }
        public string Pass { get; set; }
    }



    [RoutePrefix("api/auth")]
    public class AuthController : ApiController


    {
     

            [HttpPost]
            [Route("login")]


        public HttpResponseMessage Login(Login log)
        {
            var res = AuthService.Authenticate(log.Uname, log.Pass);
            if (res != null)
            {
                return Request.CreateResponse(HttpStatusCode.OK, res);
            }
            return Request.CreateResponse(HttpStatusCode.Unauthorized, "Username password invalid");
        }

        [HttpPost]
        [Route("logout")]
        public HttpResponseMessage Logout()
        {
            string token = null;

            if (Request.Headers.Contains("token"))
                token = Request.Headers.GetValues("token").FirstOrDefault();
            else if (Request.Headers.Authorization != null)
                token = Request.Headers.Authorization.Parameter;

            if (string.IsNullOrEmpty(token))
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Token required");

            var ok = AuthService.Logout(token);
            if (!ok) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid token");

            return Request.CreateResponse(HttpStatusCode.OK, "Logged out");
        }
    }
}
