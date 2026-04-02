using Common.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.Controllers
{
    public class ItemTaxJoinController
    {

        public ApiResult GetItemTaxJoin(string companyID, string propertyID, string ItemID)
        {
            SearchItemTaxJoinVM input = new SearchItemTaxJoinVM();
            input.PropertyID = propertyID;
            input.CompanyID = companyID;
            input.ItemID = ItemID; 
            input.PageNum = 1;
            input.PageSize = 10;

            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.ItemTaxJoinAPIRequest.ItemTaxJoin_GetList);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    if (apiresult.Data != null)
                    {
                        apiresult.Data = JsonConvert.DeserializeObject<List<ItemTaxJoinModel>>(apiresult.Data.ToString());
                    }
                    apiresult.Success = true;
                }
                return apiresult;
            }
            catch (Exception ex)
            {
                apiresult.Success = false;
                apiresult.Message = ex.Message;
                return apiresult;
            }
        }

    }
}
