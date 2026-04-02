using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ApiResult
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public dynamic Data { get; set; } = null;
        public int StatusCode { get; set; } = 200;
        public int StatusValueCode { get; set; }
    }

    public class RoleCheckModel
    {
        public string ModuleName_Term { get; set; } = string.Empty;
        public string MenuName { get; set; } = string.Empty;
        public bool IsView { get; set; } = false;
        public bool IsCreate { get; set; } = false;
        public bool IsUpdate { get; set; } = false;
        public bool IsDelete { get; set; } = false;
        public bool IsExport { get; set; } = false;
    }
}
