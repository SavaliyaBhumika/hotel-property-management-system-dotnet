using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIs.Controllers
{
    [Route("api/v1/General")]
    [ApiController]
    public class GeneralController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GeneralController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }


    }
}
