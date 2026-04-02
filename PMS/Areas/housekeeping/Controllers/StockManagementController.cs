using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Controllers;
using static DBconnection.Model.ViewModel.PurchaseorderViewModel;

namespace PMS.Areas.housekeeping.Controllers
{
    public class StockManagementController : Controller
    {
        private ProjectTermController _projectTermController;
        public StockManagementController(ProjectTermController projectTermController)
        {
            _projectTermController = projectTermController;
        }
        public IActionResult PurchaseRequestList()
        {
            return View();
        }

        public PartialViewResult PurchaseRequest(string companyId, string propertyid, string PrnID, bool isNew)
        {
            PurchaserequestnoteViewModel  model = new PurchaserequestnoteViewModel();

            var LocationTerm = _projectTermController.GetProjectTermByCategoryName(clsCommon.GetEnumDescription(Enums.TermCategory.Locations)).Data as List<ProjectTermResultVM>;
            model.Locationslist = LocationTerm;

            var UOMTerm = _projectTermController.GetProjectTermByCategoryName(clsCommon.GetEnumDescription(Enums.TermCategory.UOM)).Data as List<ProjectTermResultVM>;
            model.UomList = UOMTerm;

            ViewBag.PriorityList = clsCommon.GetTicketPrioritySelectListItems();
          

                #region Itemlist 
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
           
            if (itemresult.Success)
            {
                model.Itemlist = JsonConvert.DeserializeObject<List<ItemModel>>(itemresult.Data.ToString());
                
            }
            else
            {
                itemresult.Data = model.Itemlist;
                TempData["Message"] = itemresult.Message;
            }
            #endregion

            if (!isNew)
            {
                SearchPurchaserenotsVM modellist = new SearchPurchaserenotsVM();
                modellist.PRNID = PrnID;
                modellist.CompanyID = companyId;
                modellist.PropertyID = propertyid;

                var apiresult = new ApiResult();
                purchaserequestGetList itemmgetList = new purchaserequestGetList();

                var url = clsCommon.GetEnumDescription(Enums.PurchasereAPIRequest.GetByPurchaserenotsGetById);
                var jsonData = JsonConvert.SerializeObject(modellist, Newtonsoft.Json.Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    itemmgetList = JsonConvert.DeserializeObject<purchaserequestGetList>(apiresult.Data.ToString());
                    model.Purchasere = itemmgetList.Purchasere;
                    model.Purchaseredetail = itemmgetList.Purchaseredetail;
                   
                }
                else
                {
                    apiresult.Data = model;
                    TempData["Message"] = apiresult.Message;
                }

            }


            return PartialView("_PurchaseRequest", model);
        }


        //public IActionResult PurchaseorderList()
        //{
        //    return View();
        //}

        public PartialViewResult Purchaseorder(string companyId, string propertyid, string purchaseOrderID, bool isNew)
        {
            PurchaseorderViewModel model = new PurchaseorderViewModel();
            ViewBag.lstPurchaseorderStatus = clsCommon.GetPurchaseorderStatusListItems();

            #region Vendors Name Dropdown

            SearchVendorsVM inputmodal = new SearchVendorsVM();
            inputmodal.CompanyID = companyId;
            inputmodal.PageNum = 1;
            inputmodal.PageSize = 150;
            var VendorsNameresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.HkpWidgetAPIRequest.GetaccountVendorsList),
               JsonConvert.SerializeObject(inputmodal, Newtonsoft.Json.Formatting.Indented),
               clsCommon.GetEnumDescription(Enums.MethodType.Post));


            if (VendorsNameresult.Success)
            {
                model.VendorsNameList = JsonConvert.DeserializeObject<List<Vendors>>(VendorsNameresult.Data.ToString());
            }
            else
            {
                model.VendorsNameList = model.VendorsNameList;
                TempData["Message"] = VendorsNameresult.Message;
            }

            #endregion


            #region Itemlist 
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

            if (itemresult.Success)
            {
                model.Itemlist = JsonConvert.DeserializeObject<List<ItemModel>>(itemresult.Data.ToString());

            }
            else
            {
                itemresult.Data = model.Itemlist;
                TempData["Message"] = itemresult.Message;
            }
            #endregion

            if (!isNew)
            {
                SearchPurchaseorderVM modellist = new SearchPurchaseorderVM();
                modellist.PurchaseOrderID = purchaseOrderID;
                modellist.CompanyID = companyId;

                var apiresult = new ApiResult();
                PurchaseorderGetListByid itemmgetList = new PurchaseorderGetListByid();

                var url = clsCommon.GetEnumDescription(Enums.PurchaseorderAPIRequest.GetByPurchaseorderGetById);
                var jsonData = JsonConvert.SerializeObject(modellist, Newtonsoft.Json.Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    itemmgetList = JsonConvert.DeserializeObject<PurchaseorderGetListByid>(apiresult.Data.ToString());
                    model.Pro = itemmgetList.Pro;
                    model.Prodetail = itemmgetList.Prodetail;
                }
                else
                {
                    apiresult.Data = model;
                    TempData["Message"] = apiresult.Message;
                }

            }


            return PartialView("_Purchaseorder", model);
        }


        public IActionResult GoodsreceivedList()
        {
            return View();
        }
        public PartialViewResult Goodsreceived(string companyId, string propertyid, bool isNew)
        {
            GoodsreceivViewModel model = new GoodsreceivViewModel();
            #region Vendors Name Dropdown

            SearchPurchaseorderVM inputmodal = new SearchPurchaseorderVM();
            inputmodal.CompanyID = companyId;
            inputmodal.PageNum = 1;
            inputmodal.PageSize = 150;
            var VendorsNameresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.PurchaseorderAPIRequest.GetPurchaseorderList),
               JsonConvert.SerializeObject(inputmodal, Newtonsoft.Json.Formatting.Indented),
               clsCommon.GetEnumDescription(Enums.MethodType.Post));


            if (VendorsNameresult.Success)
            {
                model.orderlist = JsonConvert.DeserializeObject<List<Purchaseorder>>(VendorsNameresult.Data.ToString());
            }
            else
            {
                model.orderlist = model.orderlist;
                TempData["Message"] = VendorsNameresult.Message;
            }

            #endregion

            return PartialView("_Goodsreceived", model);
        }

    }
}