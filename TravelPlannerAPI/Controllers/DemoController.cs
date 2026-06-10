using System.Collections.Generic;
using System.Web.Http;

namespace TravelPlannerAPI.Controllers
{
    [RoutePrefix("api/demo")]
    public class DemoController : ApiController
    {
        private static List<string> items = new List<string> { "Hello", "World" };

        [HttpGet]
        [Route("")]
        public IHttpActionResult Get() => Ok(items);

        [HttpPost]
        [Route("")]
        public IHttpActionResult Post([FromBody] string item)
        {
            items.Add(item);
            return Ok(items);
        }
    }
}
