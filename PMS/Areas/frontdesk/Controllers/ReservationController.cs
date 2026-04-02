using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Controllers;
using static Common.Helpers.Enums;

namespace PMS.Areas.frontdesk.Controllers
{
    //[Area("frontdesk")]
    public class ReservationController : Controller
    {
        private ProjectTermController _projectTermController;
        private DiscountSetUpController _discountSetUpController;
        private RoomTypeController _roomTypeController;
        private RateCardController _rateCardController;
        private RoomController _roomController;



        public ReservationController(ProjectTermController projectTermController, DiscountSetUpController discountSetUpController, RoomTypeController roomTypeController, RateCardController rateCardController, RoomController roomController)
        {
            _projectTermController = projectTermController;
            _discountSetUpController = discountSetUpController;
            _roomTypeController = roomTypeController;
            _rateCardController = rateCardController;
            _roomController = roomController;

        }
        public IActionResult List()
        {

            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP").Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            return View();
        }

        public IActionResult Details(string id, string data, string eid)
        {
            ReservationViewModel obj = new ReservationViewModel();
            obj.Reservation.ReservationStatus_Term = "UnConfirmed";
            obj.Reservation.CheckInDate = DateTime.Now;
            obj.Reservation.CheckOutDate = DateTime.Now;
            obj.Reservation.NoOfStay = 1;
            if (!ModelState.IsValid)
            {
                return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
            }
            else
            {
                ViewBag.lstNameTitle = clsCommon.GetNameTitleSelectListItems();

                ViewBag.lstStayType = new List<ProjectTermResultVM>();
                ViewBag.lstMOP = new List<ProjectTermResultVM>();
                ViewBag.lstDiscountTerm = new List<DiscountsModel>();
                ViewBag.lstRoomType = new List<RoomTypesModel>();
                ViewBag.lstRateCard = new List<RateCardModel>();
                ViewBag.lstRoom_IDAndName = new List<RoomsModel>();

                var projectTermResult = _projectTermController.GetProjectTermByCategoryName("Stay Type,MOP", data).Data as List<ProjectTermResultVM>;
                if (projectTermResult != null)
                {
                    ViewBag.lstStayType = projectTermResult.Where(c => c.CategoryName == "Stay Type").ToList();
                    ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
                }

                var DiscountTermResult = _discountSetUpController.GetDiscountListDDL(null, data).Data as List<DiscountsModel>;
                if (DiscountTermResult != null)
                {
                    ViewBag.lstDiscountTerm = DiscountTermResult.ToList();
                }

                var RoomTypeResult = _roomTypeController.GetRoomTypeListDDL(data).Data as List<RoomTypesModel>;
                if (RoomTypeResult != null)
                {
                    ViewBag.lstRoomType = RoomTypeResult.ToList();
                }

                if (!string.IsNullOrEmpty(id))
                {
                    var apiresult = new ApiResult();
                    apiresult.Data = new ReservationViewModel();
                    SearchReservationVM input = new SearchReservationVM();
                    input.ReservationID = id;

                    var url = clsCommon.GetEnumDescription(Enums.ReservationAPIRequest.GetReservationAllDetailsByID);
                    var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                    if (apiresult.Success)
                    {
                        obj = JsonConvert.DeserializeObject<ReservationViewModel>(apiresult.Data.ToString());
                    }

                    SearchRateCardVM RCinput = new SearchRateCardVM();
                    RCinput.RateType_Term = "Room Rate";
                    RCinput.StayType_Term = obj.Reservation.StayType_Term;
                    RCinput.RoomTypeID = obj.Reservation.RoomTypeID;
                    var RateCardResult = _rateCardController.GetRatecardListDDL(RCinput, data).Data as List<RateCardModel>;
                    if (RateCardResult != null)
                    {
                        ViewBag.lstRateCard = RateCardResult.ToList();
                    }

                    SearchGetAllVacantRoomVM Rno = new SearchGetAllVacantRoomVM();
                    Rno.RoomTypeID = obj.Reservation.RoomTypeID;
                    Rno.CheckInDate = obj.Reservation.CheckInDate.Value;
                    Rno.CheckOutDate = obj.Reservation.CheckOutDate.Value;
                    Rno.IsForTotal = false;
                    Rno.ReservationIDs = obj.Reservation.ReservationID;

                    var RoomResult = _roomController.GetAllVacantRoom(Rno, data).Data as List<RoomsModel>;
                    if (RoomResult != null)
                    {
                        ViewBag.lstRoom_IDAndName = RoomResult.ToList();
                    }
                }
                else if (!string.IsNullOrEmpty(eid))
                {
                    var apiresult = new ApiResult();
                    apiresult.Data = new ReservationEnquiryViewModel();
                    SearchReservationEnquiryVM input = new SearchReservationEnquiryVM();
                    input.EnquiryID = eid;

                    var url = clsCommon.GetEnumDescription(Enums.ReservationAPIRequest.GetReservationEnquiryAllDetailsByID);
                    var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                    if (apiresult.Success)
                    {
                        ReservationEnquiryViewModel Eobj = JsonConvert.DeserializeObject<ReservationEnquiryViewModel>(apiresult.Data.ToString());
                        if (obj.Reservation.CheckInDate <= Eobj.ReservationEnquiry.CheckInDate)
                        {
                            obj.Reservation.CheckInDate = Eobj.ReservationEnquiry.CheckInDate;
                        }
                        obj.Reservation.CheckOutDate = Eobj.ReservationEnquiry.CheckOutDate;
                        obj.Reservation.NoOfStay = Eobj.ReservationEnquiry.NoOfStay;
                        obj.Reservation.RateID = Eobj.ReservationEnquiry.RateID;
                        obj.Reservation.RoomTypeID = Eobj.ReservationEnquiry.RoomTypeID;
                        obj.Reservation.RoomTypeName = Eobj.ReservationEnquiry.RoomTypeName;
                        obj.Reservation.StayType_Term = Eobj.ReservationEnquiry.StayType_Term;
                        obj.Reservation.MemberID = Eobj.ReservationEnquiry.RefMemberID;
                        obj.Reservation.MemberName = Eobj.ReservationEnquiry.Title + ' ' + Eobj.ReservationEnquiry.FirstName + ' ' + Eobj.ReservationEnquiry.LastName;
                        obj.Member.Add1 = Eobj.ReservationEnquiry.Add1;
                        obj.Member.Country = Eobj.ReservationEnquiry.Country;
                        obj.Member.EMail = Eobj.ReservationEnquiry.EMail;
                        obj.Member.FirstName = Eobj.ReservationEnquiry.FirstName;
                        obj.Member.LastName = Eobj.ReservationEnquiry.LastName;
                        obj.Member.MobileNo = Eobj.ReservationEnquiry.MobileNo;
                        obj.Member.State = Eobj.ReservationEnquiry.State;
                        obj.Member.Title = Eobj.ReservationEnquiry.Title;
                        obj.Member.City = Eobj.ReservationEnquiry.City;
                        obj.Member.CompanyName = Eobj.ReservationEnquiry.CompanyName;
                        obj.Member.MemberID = Eobj.ReservationEnquiry.RefMemberID;
                        obj.MemBankDetail.MemberID = Eobj.MemBankDetail.MemberID;
                        obj.MemBankDetail.MemBankDetailID = Eobj.MemBankDetail.MemBankDetailID;
                        obj.MemBankDetail.ACBankName = Eobj.MemBankDetail.ACBankName;
                        obj.MemBankDetail.ACNo = Eobj.MemBankDetail.ACNo;
                        obj.MemBankDetail.ACHolderName = Eobj.MemBankDetail.ACHolderName;
                        obj.MemBankDetail.ACIFSCCode = Eobj.MemBankDetail.ACIFSCCode;
                        obj.MemBankDetail.ACBranchName = Eobj.MemBankDetail.ACBranchName;
                        obj.MemBankDetail.UpdateLog = Eobj.MemBankDetail.UpdateLog;

                        SearchRateCardVM RCinput = new SearchRateCardVM();
                        RCinput.RateType_Term = "Room Rate";
                        RCinput.StayType_Term = obj.Reservation.StayType_Term;
                        RCinput.RoomTypeID = obj.Reservation.RoomTypeID;
                        var RateCardResult = _rateCardController.GetRatecardListDDL(RCinput, data).Data as List<RateCardModel>;
                        if (RateCardResult != null)
                        {
                            ViewBag.lstRateCard = RateCardResult.ToList();
                        }

                        SearchGetAllVacantRoomVM Rno = new SearchGetAllVacantRoomVM();
                        Rno.RoomTypeID = obj.Reservation.RoomTypeID;
                        Rno.CheckInDate = obj.Reservation.CheckInDate.Value;
                        Rno.CheckOutDate = obj.Reservation.CheckOutDate.Value;
                        Rno.IsForTotal = false;
                        Rno.ReservationIDs = obj.Reservation.ReservationID;

                        var RoomResult = _roomController.GetAllVacantRoom(Rno, data).Data as List<RoomsModel>;
                        if (RoomResult != null)
                        {
                            ViewBag.lstRoom_IDAndName = RoomResult.ToList();
                        }

                    }

                }
            }
            return View(obj);
        }

        public PartialViewResult CheckInReservation(string id, string data)
        {
            ReservationViewModel obj = new ReservationViewModel();
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            ViewBag.CheckInPayment = 0;
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", data).Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            if (!string.IsNullOrEmpty(id))
            {
                var apiresult = new ApiResult();
                apiresult.Data = new ReservationViewModel();
                SearchReservationVM input = new SearchReservationVM();
                input.ReservationID = id;

                var url = clsCommon.GetEnumDescription(Enums.ReservationAPIRequest.GetReservationAllDetailsByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                if (apiresult.Success)
                {
                    obj = JsonConvert.DeserializeObject<ReservationViewModel>(apiresult.Data.ToString());
                }


                SearchGetAllVacantRoomVM Rno = new SearchGetAllVacantRoomVM();
                Rno.RoomTypeID = obj.Reservation.RoomTypeID;
                Rno.CheckInDate = obj.Reservation.CheckInDate.Value;
                Rno.CheckOutDate = obj.Reservation.CheckOutDate.Value;
                Rno.IsForTotal = false;
                Rno.ReservationIDs = obj.Reservation.ReservationID;

                var RoomResult = _roomController.GetAllVacantRoom(Rno, data).Data as List<RoomsModel>;
                if (RoomResult != null)
                {
                    ViewBag.lstRoom_IDAndName = RoomResult.ToList();
                }

                ReservationTransaction_CalculateCheckInPayment inputCheckInPayment = new ReservationTransaction_CalculateCheckInPayment();
                inputCheckInPayment.ReservationID = id;
                inputCheckInPayment.IsForCheckIn = true;
                inputCheckInPayment.CheckInDate = obj.Reservation.CheckInDate.Value;

                var urlCheckInPayment = clsCommon.GetEnumDescription(Enums.ReservationTransactionAPIRequest.CalculateCheckInPayment);
                var jsonDataCheckInPayment = JsonConvert.SerializeObject(inputCheckInPayment, Formatting.Indented);
                var CheckInPaymentresult = CommonService.CallWebAPIMethod(urlCheckInPayment, jsonDataCheckInPayment, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                if (CheckInPaymentresult.Success)
                {
                    ReservationCheckInPayment objCheckInPayment = new ReservationCheckInPayment();
                    objCheckInPayment = JsonConvert.DeserializeObject<ReservationCheckInPayment>(CheckInPaymentresult.Data.ToString());
                    if (objCheckInPayment != null)
                    {
                        if (objCheckInPayment.Amt != null)
                        {
                            ViewBag.CheckInPayment = objCheckInPayment.Amt;
                        }
                    }
                }
            }
            return PartialView("_CheckInReservation", obj);
        }

        public IActionResult Enquiry()
        {
            return View();
        }

        public IActionResult EnquiryDetails(string id, string data)
        {
            ReservationEnquiryViewModel obj = new ReservationEnquiryViewModel();
            obj.ReservationEnquiry.CheckInDate = DateTime.Now;
            obj.ReservationEnquiry.CheckOutDate = DateTime.Now;
            if (!ModelState.IsValid)
            {
                return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
            }
            else
            {
                ViewBag.lstNameTitle = clsCommon.GetNameTitleSelectListItems();
                ViewBag.lstSalesType = clsCommon.GetSalesTypeSelectListItems();
                ViewBag.lstSourceOfBusinesss = clsCommon.GetSourceOfBusinesssSelectListItems();
                ViewBag.lstRoomType = new List<RoomTypesModel>();
                ViewBag.lstStayType = new List<ProjectTermResultVM>();
                ViewBag.lstRateCard = new List<RateCardModel>();

                var projectTermResult = _projectTermController.GetProjectTermByCategoryName("Stay Type,MOP", data).Data as List<ProjectTermResultVM>;
                if (projectTermResult != null)
                {
                    ViewBag.lstStayType = projectTermResult.Where(c => c.CategoryName == "Stay Type").ToList();
                }

                var RoomTypeResult = _roomTypeController.GetRoomTypeListDDL(data).Data as List<RoomTypesModel>;
                if (RoomTypeResult != null)
                {
                    ViewBag.lstRoomType = RoomTypeResult.ToList();
                }

                if (!string.IsNullOrEmpty(id))
                {
                    var apiresult = new ApiResult();
                    apiresult.Data = new ReservationEnquiryViewModel();
                    SearchReservationEnquiryVM input = new SearchReservationEnquiryVM();
                    input.EnquiryID = id;

                    var url = clsCommon.GetEnumDescription(Enums.ReservationAPIRequest.GetReservationEnquiryAllDetailsByID);
                    var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                    if (apiresult.Success)
                    {
                        obj = JsonConvert.DeserializeObject<ReservationEnquiryViewModel>(apiresult.Data.ToString());
                    }

                    SearchRateCardVM RCinput = new SearchRateCardVM();
                    RCinput.RateType_Term = "Room Rate";
                    RCinput.StayType_Term = obj.ReservationEnquiry.StayType_Term;
                    RCinput.RoomTypeID = obj.ReservationEnquiry.RoomTypeID;
                    var RateCardResult = _rateCardController.GetRatecardListDDL(RCinput, data).Data as List<RateCardModel>;
                    if (RateCardResult != null)
                    {
                        ViewBag.lstRateCard = RateCardResult.ToList();
                    }

                    SearchGetAllVacantRoomVM Rno = new SearchGetAllVacantRoomVM();
                    Rno.RoomTypeID = obj.ReservationEnquiry.RoomTypeID;
                    Rno.CheckInDate = obj.ReservationEnquiry.CheckInDate.Value;
                    Rno.CheckOutDate = obj.ReservationEnquiry.CheckOutDate.Value;
                    Rno.IsForTotal = false;
                    Rno.ReservationIDs = obj.ReservationEnquiry.ReservationID;

                }
            }
            return View(obj);
        }

        public IActionResult RoomAvailability(string data)
        {

            return View();
        }

        public PartialViewResult MoveRoom(string id, string data)
        {
            ReservationViewModel obj = new ReservationViewModel();
            if (!string.IsNullOrEmpty(id))
            {
                ViewBag.lstRoomType = new List<RoomTypesModel>();
                ViewBag.lstRateCard = new List<RateCardModel>();
                ViewBag.lstRoom_IDAndName = new List<RoomsModel>();
                ViewBag.lstDiscountTerm = new List<DiscountsModel>();
                ViewBag.lstMOP = new List<ProjectTermResultVM>();

                var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP").Data as List<ProjectTermResultVM>;
                if (projectTermResult != null)
                {
                    ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
                }

                var apiresult = new ApiResult();
                apiresult.Data = new ReservationViewModel();
                SearchReservationVM input = new SearchReservationVM();
                input.ReservationID = id;

                var url = clsCommon.GetEnumDescription(Enums.ReservationAPIRequest.GetReservationAllDetailsByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                if (apiresult.Success)
                {
                    obj = JsonConvert.DeserializeObject<ReservationViewModel>(apiresult.Data.ToString());
                }

                var RoomTypeResult = _roomTypeController.GetRoomTypeListDDL(data).Data as List<RoomTypesModel>;
                if (RoomTypeResult != null)
                {
                    ViewBag.lstRoomType = RoomTypeResult.ToList();
                }

                SearchRateCardVM RCinput = new SearchRateCardVM();
                RCinput.RateType_Term = "Room Rate";
                RCinput.StayType_Term = obj.Reservation.StayType_Term;
                RCinput.RoomTypeID = obj.Reservation.RoomTypeID;
                var RateCardResult = _rateCardController.GetRatecardListDDL(RCinput, data).Data as List<RateCardModel>;
                if (RateCardResult != null)
                {
                    ViewBag.lstRateCard = RateCardResult.ToList();
                }

                SearchGetAllVacantRoomVM Rno = new SearchGetAllVacantRoomVM();
                Rno.RoomTypeID = obj.Reservation.RoomTypeID;
                Rno.CheckInDate = obj.Reservation.CheckInDate.Value;
                Rno.CheckOutDate = obj.Reservation.CheckOutDate.Value;
                Rno.IsForTotal = false;
                Rno.ReservationIDs = obj.Reservation.ReservationID;

                var RoomResult = _roomController.GetAllVacantRoom(Rno, data).Data as List<RoomsModel>;
                if (RoomResult != null)
                {
                    ViewBag.lstRoom_IDAndName = RoomResult.ToList();
                }

                var DiscountTermResult = _discountSetUpController.GetDiscountListDDL(null, data).Data as List<DiscountsModel>;
                if (DiscountTermResult != null)
                {
                    ViewBag.lstDiscountTerm = DiscountTermResult.ToList();
                }

                SearchNoticeVM noticeInput = new SearchNoticeVM();
                noticeInput.ReservationID = input.ReservationID;
                noticeInput.NoticeType_Term = NoticeTypeTerm.MoveRoom.ToString();

                var noticeUrl = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetReservationNoticeList);
                var noticeJsonData = JsonConvert.SerializeObject(noticeInput, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(noticeUrl, noticeJsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                if (apiresult.Success)
                {
                    ViewBag.lstNoticeTypeList = JsonConvert.DeserializeObject<List<dynamic>>(apiresult.Data.ToString());
                }
            }
            return PartialView("_MoveRoom", obj);
        }

        public PartialViewResult ExtendReservation(string id, string data)
        {

            ReservationViewModel obj = new ReservationViewModel();
            if (!string.IsNullOrEmpty(id))
            {
                ViewBag.lstDiscountTerm = new List<DiscountsModel>();
                var apiresult = new ApiResult();
                apiresult.Data = new ReservationViewModel();
                SearchReservationVM input = new SearchReservationVM();
                input.ReservationID = id;

                var url = clsCommon.GetEnumDescription(Enums.ReservationAPIRequest.GetReservationAllDetailsByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                if (apiresult.Success)
                {
                    obj = JsonConvert.DeserializeObject<ReservationViewModel>(apiresult.Data.ToString());
                }

                var DiscountTermResult = _discountSetUpController.GetDiscountListDDL(null, data).Data as List<DiscountsModel>;
                if (DiscountTermResult != null)
                {
                    ViewBag.lstDiscountTerm = DiscountTermResult.ToList();
                }

                SearchNoticeVM noticeInput = new SearchNoticeVM();
                noticeInput.ReservationID = id;
                noticeInput.NoticeType_Term = NoticeTypeTerm.Extension.ToString();

                var noticeUrl = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetReservationNoticeList);
                var noticeJsonData = JsonConvert.SerializeObject(noticeInput, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(noticeUrl, noticeJsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                if (apiresult.Success)
                {
                    ViewBag.lstNoticeTypeList = JsonConvert.DeserializeObject<List<dynamic>>(apiresult.Data.ToString());
                }

            }
            return PartialView("_ExtendReservation", obj);
        }

        public PartialViewResult ReservationPayment(string data)
        {
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", data).Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            return PartialView("_ReservationPayment");
        }

        public PartialViewResult ReservationDeposit(string data)
        {
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", data).Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            return PartialView("_ReservationDeposit");
        }

        public PartialViewResult CheckOutReservation(GetCheckOutReservationDataModel input, string data)
        {
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", data).Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            var apiresult = new ApiResult();

            CheckOutReservationViewModel obj = new CheckOutReservationViewModel();

            var url = clsCommon.GetEnumDescription(Enums.ReservationAPIRequest.GetCheckOutReservationData);
            var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
            if (apiresult.Success)
            {
                obj = JsonConvert.DeserializeObject<CheckOutReservationViewModel>(apiresult.Data.ToString());
            }

            SearchNoticeVM noticeInput = new SearchNoticeVM();
            noticeInput.ReservationID = input.ReservationID;
            noticeInput.NoticeType_Term = NoticeTypeTerm.Checkout.ToString();

            var noticeUrl = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetReservationNoticeList);
            var noticeJsonData = JsonConvert.SerializeObject(noticeInput, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(noticeUrl, noticeJsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
            if (apiresult.Success)
            {
                ViewBag.lstNoticeTypeList = JsonConvert.DeserializeObject<List<dynamic>>(apiresult.Data.ToString());
            }

            return PartialView("_CheckOutReservation", obj);
        }

        public PartialViewResult CancelReservation(string id, string data)
        {
            CancelReservationViewModel obj = new CancelReservationViewModel();
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", data).Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            if (!string.IsNullOrEmpty(id))
            {
                var apiresult = new ApiResult();
                SearchReservationVM input = new SearchReservationVM();
                input.ReservationID = id;

                var url = clsCommon.GetEnumDescription(Enums.ReservationAPIRequest.GetByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                if (apiresult.Success)
                {
                    obj.Reservation = JsonConvert.DeserializeObject<ReservationModel>(apiresult.Data.ToString());
                }


                var CRCapiresult = new ApiResult();
                ReservationTransaction_GetCancelReservationCharges CRCinput = new ReservationTransaction_GetCancelReservationCharges();
                CRCinput.ReservationID = id;

                var CRCurl = clsCommon.GetEnumDescription(Enums.ReservationTransactionAPIRequest.GetCancelReservationCharges);
                var CRCjsonData = JsonConvert.SerializeObject(CRCinput, Formatting.Indented);
                CRCapiresult = CommonService.CallWebAPIMethod(CRCurl, CRCjsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                if (CRCapiresult.Success)
                {
                    obj.CancelReservationChargesAndDepositList = JsonConvert.DeserializeObject<CancelReservationChargesAndDepositListModel>(CRCapiresult.Data.ToString());
                }
            }
            return PartialView("_CancelReservation", obj);
        }

        public PartialViewResult SearchReservation(string header, string operation)
        {
            if (string.IsNullOrEmpty(header))
                header = "Search Reservation";

            if (string.IsNullOrEmpty(operation))
                operation = "Search Reservation";

            ViewBag.header = header;
            ViewBag.operation = operation;

            return PartialView("_ReservationSearch");
        }
    }
}