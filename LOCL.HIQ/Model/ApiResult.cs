using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LOCL.HIQ.Model
{
    public class ApiResult
    {
            public bool Success { get; set; } = false;
            public string Message { get; set; } = string.Empty;
            public dynamic Data { get; set; } = null;
            public int StatusCode { get; set; } = 200;
            public int StatusValueCode { get; set; }
    }
}
