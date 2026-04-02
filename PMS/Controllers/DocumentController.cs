using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DBconnection.Model;
using Microsoft.AspNetCore.Mvc;
using Common.Helpers;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{
    public class DocumentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public ApiResult GetDocumentByID(string companyID, string propertyID, string associationID, string associationTypeTerm, string token=null)
        {
            SearchDocumentVM input = new SearchDocumentVM();
            input.PropertyID = propertyID;
            input.CompanyID = companyID;
            input.AssociationID =    associationID;
            input.AssociationType_Term = associationTypeTerm;
            input.PageNum = 1;
            input.PageSize = 10;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.DocumentAPIRequest.GetDocumentByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
                var response = new List<DocumentModel>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<DocumentModel>>(apiresult.Data.ToString());
                    apiresult.Data = response;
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