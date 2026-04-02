using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace PMS.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public ApiResult GetContactByID(string companyID, string propertyID, string contactID, string associationID, string associationTypeTerm, string token=null)
        {
            SearchContactVM input = new SearchContactVM();
            input.PropertyID = propertyID;
            input.CompanyID = companyID;
            input.ContactID = contactID;
            input.AssociationID = associationID;
            input.AssociationType_Tern = associationTypeTerm;

            input.PageNum = 1;
            input.PageSize = 1;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.ContactAPIRequest.GetContactByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
            
                if (apiresult.Success)
                {
                    if (apiresult.Data != null)
                    {
                        apiresult.Data = JsonConvert.DeserializeObject<ContactModel>(apiresult.Data.ToString());
                        apiresult.Data.jsonOldData = JsonConvert.SerializeObject(apiresult.Data);
                    } 
                    apiresult.Success = true;
                }
                return apiresult;
            }
            catch (Exception ex)
            {
                apiresult.Message = ex.Message;
                return apiresult;
            }
        }

    }
}