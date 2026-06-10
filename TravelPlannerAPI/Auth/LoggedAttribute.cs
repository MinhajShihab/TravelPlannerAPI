using BIL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace TravelPlannerAPI.Auth
{
    public class LoggedAttribute : AuthorizationFilterAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            string token = null;

            if (actionContext.Request.Headers.TryGetValues("token", out var vals))
                token = vals.FirstOrDefault();

            if (string.IsNullOrEmpty(token) && actionContext.Request.Headers.Authorization != null)
                token = actionContext.Request.Headers.Authorization.Parameter;

            if (string.IsNullOrEmpty(token) || !AuthService.IsTokenValid(token))
            {
                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, "Unauthorized");
                return;
            }

            base.OnAuthorization(actionContext);
        }
    }
}