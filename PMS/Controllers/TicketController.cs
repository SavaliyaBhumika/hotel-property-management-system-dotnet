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

namespace PMS.Controllers
{
    public class TicketController : Controller
    {
        private RoomTypeController _roomTypeController;
        public TicketController (RoomTypeController roomTypeController) {
            _roomTypeController = roomTypeController;
        }
        public PartialViewResult TicketDetail(string ticketId,bool isNew)
        {
            TicketViewModel response = new TicketViewModel();
            ViewBag.lstTicketCategory = clsCommon.GetTicketCategorySelectListItems();
            ViewBag.lstTicketTerm = clsCommon.GetTicketTermSelectListItems();
            ViewBag.lstTicketStatus = clsCommon.GetTicketStatusSelectListItems();
            ViewBag.lstTicketPriority = clsCommon.GetTicketPrioritySelectListItems();
            ViewBag.lstTicketIssueTerm = clsCommon.GetTicketIssueTermSelectListItems();
            ViewBag.lstTicketLocationTerm = clsCommon.GetTicketLocationTermSelectListItems();
            ViewBag.lstRoomType = new List<RoomTypesModel>();
            ViewBag.isNew = isNew;
            var RoomTypeResult = _roomTypeController.GetRoomTypeListDDL().Data as List<RoomTypesModel>;
            if (RoomTypeResult != null)
            {
                ViewBag.lstRoomType = RoomTypeResult.ToList();
            }
            if (!isNew) {
                var apiresult = new ApiResult();
                SearchTicketVM ticket = new SearchTicketVM() {
                    TicketID = ticketId,
                    PageNum = 1,
                    PageSize = 1000
                };

                var ticketurl = clsCommon.GetEnumDescription(Enums.TicketAPIRequest.GetHKPTicketByID);
                var jsonData = JsonConvert.SerializeObject(ticket, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(ticketurl, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<TicketViewModel>(apiresult.Data.ToString());
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }

                var roomApiresult = new ApiResult();
                SearchRoomVM roomModal = new SearchRoomVM()
                {
                    RoomTypeID = response.ticketModel.RoomTypeID,
                    PageNum = 1,
                    PageSize = 1000
                };
                var roomurl = clsCommon.GetEnumDescription(Enums.RoomAPIRequest.GetRoomList);
                var roomData = JsonConvert.SerializeObject(ticket, Formatting.Indented);
                roomApiresult = CommonService.CallWebAPIMethod(roomurl, roomData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (roomApiresult.Success)
                {
                    ViewBag.lstRoom = JsonConvert.DeserializeObject<List<RoomsModel>>(roomApiresult.Data.ToString());
                }
                else
                {
                    TempData["Message"] = apiresult.Message;
                }
            }



            return PartialView("_TicketDetail", response);
        }
        public PartialViewResult TicketMainList()
        {

            return PartialView("_TicketMainList");
        }
        public PartialViewResult TicketList() {

            return PartialView("_TicketList");
        }
        public PartialViewResult TicketStatus(string ticketId,string companyId)
        {
            ViewBag.lstTicketStatus = clsCommon.GetTicketStatusSelectListItems();
            TicketViewModel response = new TicketViewModel();
            var apiresult = new ApiResult();
            var userresult = new ApiResult();
            SearchTicketVM ticket = new SearchTicketVM()
            {
                TicketID = ticketId,
                PageNum = 1,
                PageSize = 1000
            };
            SearchUserVM userModal = new SearchUserVM() {
                CompanyID = companyId,
                PageNum = 1,
                PageSize = 1000
            };
            var userurl = clsCommon.GetEnumDescription(Enums.UserAPIRequest.GetUserListDDL);
            var userData = JsonConvert.SerializeObject(userModal, Formatting.Indented);
            userresult = CommonService.CallWebAPIMethod(userurl, userData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (userresult.Success)
            {
                ViewBag.lstUser = JsonConvert.DeserializeObject<List<UserModel>>(userresult.Data.ToString());
            }
            else {
                ViewBag.lstUser = "";
            }

            var ticketurl = clsCommon.GetEnumDescription(Enums.TicketAPIRequest.GetHKPTicketByID);
            var jsonData = JsonConvert.SerializeObject(ticket, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(ticketurl, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<TicketViewModel>(apiresult.Data.ToString());
                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return PartialView("_TicketStatus", response);
        }
    }
}