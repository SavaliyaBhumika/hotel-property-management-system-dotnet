using Common.Helpers;
using DBconnection.Model;
using DBconnection.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;


namespace APIs.Helpers
{
    public class RoleCheck : Attribute, IActionFilter
    {
        public string ModuleName_Term { get; set; }
        public string MenuName { get; set; }
        public string ActionType { get; set; }
        public void OnActionExecuted(ActionExecutedContext context)
        {

        }

        public void OnActionExecuting(ActionExecutingContext filterContext)
        {
            bool IsPermissionToDoAction = false;
            var userIdentity = filterContext.HttpContext.User.Identity as ClaimsIdentity;

            string CompanyID = clsCommon.GetCompanyId(userIdentity);
            string PropertyID = clsCommon.GetPropertyId(userIdentity);
            string UserID = clsCommon.GetLogInUserId(userIdentity);
            string Roles = clsCommon.GetRoleIds(userIdentity);
            RoleCheckModel result = RoleRightsRepository.GetRoleDataByMenuNameAndRoleID(ModuleName_Term, MenuName, Roles, CompanyID, PropertyID, UserID);
            if (result != null)
            {
                if (ActionType.ToUpper() == "VIEW")
                {
                    IsPermissionToDoAction = result.IsView;
                }
                else if (ActionType.ToUpper() == "CREATE")
                {
                    IsPermissionToDoAction = result.IsCreate;
                }
                else if (ActionType.ToUpper() == "UPDATE")
                {
                    IsPermissionToDoAction = result.IsUpdate;
                }
                else if (ActionType.ToUpper() == "DELETE")
                {
                    IsPermissionToDoAction = result.IsDelete;
                }
                else if (ActionType.ToUpper() == "EXPORT")
                {
                    IsPermissionToDoAction = result.IsExport;
                }
                else if (ActionType.ToUpper() == "CREATE/UPDATE")
                {
                    string ID = filterContext.HttpContext.Request.Headers["Id"];
                    if (!string.IsNullOrEmpty(ID))
                    {
                        IsPermissionToDoAction = result.IsUpdate;
                    }
                    else
                    {
                        IsPermissionToDoAction = result.IsCreate;
                    }
                }
            }

            if (!IsPermissionToDoAction)
            {
                var Result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RoleCheckUnAuthorize,
                    Data = new { },
                    StatusCode = 401
                };
                filterContext.Result = new JsonResult(Result);
            }
        }
    }
}
