using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{
    public class AddressController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }


        public ApiResult GetAddressByID( string propertyID, string addressID, string associationID, string associationTypeTerm, string addressTypeTerm, string token=null)
        {
            SearchAddressVM input = new SearchAddressVM(); 
            input.AddressID = addressID;
            input.AssociationType_Term = associationTypeTerm; 
            input.AddressType_Term = addressTypeTerm;
            input.PropertyID = propertyID;
            input.AssociationID = associationID;
            input.PageNum = 1;
            input.PageSize = 1;

            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.AddressAPIRequest.GetAddressByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
               
                if (apiresult.Success)
                {
                    if (apiresult.Data != null)
                    {
                        apiresult.Data = JsonConvert.DeserializeObject<AddressResultVM>(apiresult.Data.ToString());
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

        public ApiResult GetCompanyAddressByID(string companyID, string propertyID, string addressID, string associationTypeTerm, string token =null)
        {
            SearchAddressVM input = new SearchAddressVM();
            input.PropertyID = propertyID;
            input.CompanyID = companyID;
            input.AddressID = addressID;
            input.AssociationType_Term = associationTypeTerm;
            input.PageNum = 1;
            input.PageSize = 5;

            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.AddressAPIRequest.GetCompanyAddressByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
                var response = new List<AddressResultVM>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<AddressResultVM>>(apiresult.Data.ToString());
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


        public List<AddressResultVM> GetDefaultCompanyAddress(string companyID, string propertyID, string associationID, string associationTypeTerm)
        {
            List<AddressResultVM> lst = new List<AddressResultVM>();
            if (associationTypeTerm == clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.COMPANY))
            {
                for (int i = 0; i < 2; i++)
                {
                    string AddressTypeTerm = (i == 0 ? clsCommon.GetEnumDescription(Enums.AddressTypeTerm.RegisterAddress) : clsCommon.GetEnumDescription(Enums.AddressTypeTerm.OfficeAddress));
                    AddressResultVM model = new AddressResultVM();
                    model.AddressType_Term = AddressTypeTerm;
                    model.CompanyID = companyID;
                    model.AssociationID = associationID;
                    model.AssociationType_Term = associationTypeTerm;
                    lst.Add(model);
                }
            }

            return lst;
        }


    }
}