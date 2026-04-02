using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.Areas.frontdesk.Controllers
{
    public class QuickpostController : Controller
    {
        public PartialViewResult Quickpost(string companyId, string propertyid, string folioid, string reservationID, string memberId, string roomNo, string folioNo, string name,decimal? balance)
        {
            FolioViewModel model = new FolioViewModel();
            
            try
            {
                model.folio.FolioNo = folioNo;
                model.folio.RoomNo = roomNo;
                model.folio.DisplayName = name;
                model.folio.FolioID = folioid;
                model.folio.ReservationID = reservationID;
                model.folio.MemberID = memberId;
                model.folio.Balance= balance;

                SearchAccountVM input = new SearchAccountVM();
                input.CompanyID = companyId;
                input.PageNum = 1;
                input.PageSize = 150;
                ApiResult apiresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.AccAccountAPIRequest.GetAccountListForFolio),
                    JsonConvert.SerializeObject(input, Newtonsoft.Json.Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var response = new List<AccountModel>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<AccountModel>>(apiresult.Data.ToString());
                    model.Accountlist = response.Where(c => c.HardCodeNo == 1).ToList();
                    model.Paymentlist = response.Where(c => c.HardCodeNo == 3 && c.AccountPurpose_Term == "MOP").ToList();
                }

                #region Itemlist for RateCard
                SearchItemVM itemmodel = new SearchItemVM();
                itemmodel.CompanyID = companyId;
                itemmodel.PropertyID = propertyid;
                itemmodel.PageSize = 50;
                itemmodel.SortColumn = "Item Name";
                itemmodel.SortDirection = "asc";
                itemmodel.PageNum = 1;

                var itemresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.ItemAPIRequest.GetItemList),
                    JsonConvert.SerializeObject(itemmodel, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var itemData = new List<ItemModel>();
                if (itemresult.Success)
                {
                    itemData = JsonConvert.DeserializeObject<List<ItemModel>>(itemresult.Data.ToString());
                    model.Itemlist = itemData;
                }
                #endregion
            }
            catch (Exception)
            {

            }

            return PartialView("_QuickPost", model);
        }
    }
}