using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace myProjectStart.Controllers
{
    public class myAPIController : ApiController
    {
         
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }
         
        [HttpGet]
        public string Get(int id)
        {
            return "value";
        }
         
    }
}
