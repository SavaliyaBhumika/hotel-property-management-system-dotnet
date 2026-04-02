using System;
using Microsoft.AspNetCore.Mvc;
using Common.Helpers;
using DBconnection.Model.ViewModel;
using Microsoft.Extensions.Options;
using DBconnection.Model;
using Newtonsoft.Json;
using DBconnection.Services;
using System.Collections.Generic;
using PMS.Controllers;
using static Common.Helpers.Enums;
using System.Web;
using DBconnection.Helpers;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace PMS.Areas.frontdesk.Controllers
{
    public class MemberController : Controller
    {
        private IOptions<AppSettingsModel> _appSetting;
        private DocumentController _documentController;
        private ProjectTermController _projectTermController;
        private RoomTypeController _roomTypeController;
        private RoomController _roomController;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MemberController(IOptions<AppSettingsModel> appSetting, DocumentController documentController, ProjectTermController projectTermController, RoomTypeController roomTypeController, RoomController roomController, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _appSetting = appSetting;
            _documentController = documentController;
            _projectTermController = projectTermController;
            _roomTypeController = roomTypeController;
            _roomController = roomController;

        }
        public IActionResult List()
        {
            return View();
        }

        public PartialViewResult MemberAddUpdate(String CompanyId, String MemberId, bool isNew)
        {
            MemberViewModel obj = new MemberViewModel();
            ViewBag.lstNameTitle = clsCommon.GetNameTitleSelectListItems();
            ViewBag.lstMemberType = clsCommon.GetMemberTypeSelectListItems();
            ViewBag.lstGenderList = clsCommon.GetGenderListSelectListItems();
            ViewBag.lstBloodGroup = clsCommon.GetBloodGroupListSelectListItems();
            ViewBag.lstNationalityList = clsCommon.GetNationalityListSelectListItems();
            ViewBag.lstOccupationType = clsCommon.GetOccupationTypeSelectListItems();
            ViewBag.lstMealPreferenceList = clsCommon.GetMealPreferenceListSelectListItems();
            ViewBag.lstStatusList = clsCommon.GetStatusListSelectListItems();
            ViewBag.lstForeginCountryList = clsCommon.GetForeginCountryListSelectListItems();

            if (!isNew)
            {
                obj.member.CompanyID = CompanyId;
                obj.member.MemberID = MemberId;

                var apiresult = new ApiResult();
                apiresult.Data = new MemberViewModel();
                SearchMemberVM input = new SearchMemberVM();
                input.MemberID = MemberId;

                var url = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetMemberDetailsByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    obj = JsonConvert.DeserializeObject<MemberViewModel>(apiresult.Data.ToString());
                }

            }

            ViewBag.defaultPath = Constants.defaultImage;

            return PartialView("_MemberAddUpdate", obj);
        }

        public PartialViewResult LikeDisLike(String CompanyId, String PropertyId, String MemberId)
        {
            LikesDislikesModel obj = new LikesDislikesModel();
            obj.CompanyID = CompanyId;
            obj.PropertyID = PropertyId;
            obj.MemberID = MemberId;
            ViewBag.likeDislikeList = clsCommon.GetLikeDislikeListSelectListItems();

            return PartialView("_LikeDisLike", obj);
        }

        public PartialViewResult MemberBankDetail(String CompanyId, String MemberId)
        {
            MemberBankDetailModel obj = new MemberBankDetailModel();
            obj.CompanyID = CompanyId;
            obj.MemberID = MemberId;

            if (!string.IsNullOrEmpty(MemberId))
            {
                var apiresult = new ApiResult();
                apiresult.Data = new MemberBankDetailModel();

                var url = clsCommon.GetEnumDescription(Enums.MemberBankDetailAPIRequest.GetByID);
                var jsonData = JsonConvert.SerializeObject(obj, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success && apiresult.Data != null)
                {
                    obj = JsonConvert.DeserializeObject<MemberBankDetailModel>(apiresult.Data.ToString());
                }
                else
                {
                    obj = new MemberBankDetailModel();
                }
            }
            return PartialView("_MemberBankDetailModal", obj);
        }

        public PartialViewResult MemberDocumentUpload(String CompanyId, String MemberId, bool isNew)
        {
            List<MemberDocumentModel> obj = new List<MemberDocumentModel>();
            List<MemberDocumentModel> defaultDocumentList = new List<MemberDocumentModel>();
            MemberDocumentModel input = new MemberDocumentModel();
            input.CompanyID = CompanyId;
            input.AssociattionID = MemberId;
            input.MemberID = MemberId;

            if (!string.IsNullOrEmpty(MemberId))
            {
                var apiresult = new ApiResult();
                input.MemberID = MemberId;

                var url = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetMemberDocumentByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                defaultDocumentList = GetDefaultMemberDocument(MemberId);
                if (apiresult.Success && apiresult.Data.Count > 0)
                {
                    obj = JsonConvert.DeserializeObject<List<MemberDocumentModel>>(apiresult.Data.ToString());

                    if (obj != null && obj.Count > 0)
                    {
                        defaultDocumentList.ForEach((item) =>
                        {
                            var uploadedDocumentID = obj.Find(ele => ele.DocumentTitle == item.DocumentTitle)?.DocumentID;

                            if (string.IsNullOrEmpty(uploadedDocumentID))
                            {
                                MemberDocumentModel doc = new MemberDocumentModel();

                                doc.DocumentID = item.DocumentID;
                                doc.AssociattionID = item.AssociattionID;
                                doc.AssociationType_Term = "MEMBER";
                                doc.CompanyID = input.CompanyID;
                                doc.Status_Term = "ACTIVE";
                                doc.DocumentTitle = item.DocumentTitle;
                                doc.DocumentNo = item.DocumentNo;
                                obj.Add(doc);
                            }

                        });
                    }
                }
                else
                {
                    obj = defaultDocumentList;
                }
                obj.Sort((doc1, doc2) => doc1.DocumentTitle.CompareTo(doc2.DocumentTitle));
            }
            ViewBag.FileExtension = Constants.DocumentExtension;
            return PartialView("_MemberDocumentUpload", obj);
        }

        public List<MemberDocumentModel> GetDefaultMemberDocument(string MemberId)
        {
            List<MemberDocumentModel> obj = new List<MemberDocumentModel>();

            foreach (var item in Constants.MemberDocumentTitle)
            {
                MemberDocumentModel doc = new MemberDocumentModel();
                doc.DocumentTitle = item;
                doc.AssociattionID = MemberId;
                obj.Add(doc);
            }

            return obj;
        }

        public PartialViewResult MemberComplain(String CompanyId, String PropertyId, String MemberId)
        {
            ResMemberComplainModel obj = new ResMemberComplainModel();
            obj.CompanyID = CompanyId;
            obj.PropertyID = PropertyId;
            obj.MemberID = MemberId;
            ViewBag.memberComplainList = clsCommon.GetMemberComplainListSelectListItems();

            return PartialView("_MemberComplain", obj);
        }

        public PartialViewResult MemberComment(String CompanyId, String PropertyId, String MemberId)
        {
            ReservationMemberCommentsModel input = new ReservationMemberCommentsModel();

            ReservationMemberModel ReservatioNoModel = new ReservationMemberModel();

            //get reservation member data object
            ResMemberComment resMemberInput = new ResMemberComment();
            resMemberInput.MemberID = MemberId;

            MemberCommentsViewModel DDLS = new MemberCommentsViewModel();
            ReservatioNoModel.MemberID = MemberId;

            var apiResult = new ApiResult();
            input.MemberID = MemberId;
            input.CompanyID = CompanyId;
            ViewBag.memberStatusTermist = clsCommon.GetStatusTermListListSelectListItems();
            if (!string.IsNullOrEmpty(MemberId))
            {
                var ReservatioNoModelUrl = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetReservatioNoList);
                var ReservatioNoModelJsonData = JsonConvert.SerializeObject(ReservatioNoModel, Formatting.Indented);
                apiResult = CommonService.CallWebAPIMethod(ReservatioNoModelUrl, ReservatioNoModelJsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiResult.Success && apiResult.Data != null)
                {
                    DDLS.ReservationMemberModel = JsonConvert.DeserializeObject<List<ReservationMemberModel>>(apiResult.Data.ToString());
                }
                DDLS.ReservationMemberComments = GetCommentTerm(MemberId);
                input.memberComments = DDLS;


                var GetCommentByIdUrl = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetCommentByID);
                var GetCommentByIdJsonData = JsonConvert.SerializeObject(resMemberInput, Formatting.Indented);
                apiResult = CommonService.CallWebAPIMethod(GetCommentByIdUrl, GetCommentByIdJsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiResult.Success && apiResult.Data != null)
                {
                    input.memberComments.ResMemberComment = JsonConvert.DeserializeObject<List<ResMemberComment>>(apiResult.Data.ToString());
                }

            }
            return PartialView("_MemberComment", input);
        }

        public List<ReservationMemberCommentsModel> GetCommentTerm(string MemberId)
        {
            List<ReservationMemberCommentsModel> obj = new List<ReservationMemberCommentsModel>();

            foreach (var item in Constants.MemberCommentTerm)
            {
                ReservationMemberCommentsModel doc = new ReservationMemberCommentsModel();
                doc.Comment_Term = item;
                doc.MemberID = MemberId;
                obj.Add(doc);
            }

            return obj;
        }

        public PartialViewResult MemberPreferences(String CompanyId, String PropertyId, String MemberId)
        {
            ResMemberPreferencesModel obj = new ResMemberPreferencesModel();

            var response = new ResMemberPreferencesViewModel();

            obj.CompanyID = CompanyId;
            obj.PropertyID = PropertyId;
            obj.MemberID = MemberId;

            var MemberPreferencesTerm = _projectTermController.GetProjectTermByCategoryName(clsCommon.GetEnumDescription(Enums.TermCategory.MemberPreferences)).Data as List<ProjectTermResultVM>;
            response.MemberPreferencesTerm = MemberPreferencesTerm;

            return PartialView("_MemberPreferences", response);
        }

        public PartialViewResult MemberHistory(string CompanyId, string PropertyId, string MemberId, string FirstName, string LastName, string ContactNo)
        {
            var result = new ApiResult();
            var response = new List<dynamic>();

            SearchMemberHistory model = new SearchMemberHistory();
            model.CompanyID = CompanyId;
            model.PropertyID = PropertyId;
            model.MemberID = MemberId;

            var url = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.MemberHistoryList);
            var Data = JsonConvert.SerializeObject(model, Formatting.Indented);
            result = CommonService.CallWebAPIMethod(url, Data, clsCommon.GetEnumDescription(Enums.MethodType.Post), null);
            if (result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(result.Data.ToString());
            }

            ViewBag.FirstName = FirstName;
            ViewBag.LastName = LastName;
            ViewBag.ContactNo = ContactNo;

            return PartialView("_MemberHistory", response);
        }


        #region AddNewBlockRoom
        public IActionResult BlockRoomList()
        {
            return View();
        }

        public IActionResult BlockRoomDetails(string CompanyId, string BlockRoomId, bool isNew, string data)
        {
            BlockRoomViewModel obj = new BlockRoomViewModel();
            if (!ModelState.IsValid)
            {
                return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
            }
            else
            {
                ViewBag.lstRoomType = new List<RoomTypesModel>();
                ViewBag.lstRoom_IDAndName = new List<RoomsModel>();

                var RoomTypeResult = _roomTypeController.GetRoomTypeListDDL(data).Data as List<RoomTypesModel>;
                if (RoomTypeResult != null)
                {
                    ViewBag.lstRoomType = RoomTypeResult.ToList();
                }

                if (!string.IsNullOrEmpty(BlockRoomId) && !isNew)
                {
                    obj.BlockRoom.CompanyID = CompanyId;
                    obj.BlockRoom.BlockRoomID = BlockRoomId;

                    var apiresult = new ApiResult();
                    apiresult.Data = new BlockRoomViewModel();
                    SearchBlockRoomVM input = new SearchBlockRoomVM();
                    input.BlockRoomID = BlockRoomId;

                    var url = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetBlockRoomDetailsByID);
                    var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                    if (apiresult.Success)
                    {
                        obj = JsonConvert.DeserializeObject<BlockRoomViewModel>(apiresult.Data.ToString());
                    }

                    SearchGetAllVacantRoomVM Rno = new SearchGetAllVacantRoomVM();
                    Rno.RoomTypeID = obj.BlockRoom.RoomTypeID;

                    var RoomResult = _roomController.GetAllVacantRoom(Rno, data).Data as List<RoomsModel>;
                    if (RoomResult != null)
                    {
                        ViewBag.lstRoom_IDAndName = RoomResult.Where(x => x.RoomID == x.RefRoomID).ToList();
                    }
                }
            }
            return View(obj);

        }
        #endregion

        #region Notice List
        public IActionResult NoticeList()
        {
            ViewBag.lstNoticeTypeTerm = clsCommon.GetNoticeTypeTermListItems();
            ViewBag.lstNoticeStatus = clsCommon.GetNoticeStatusListItems();
            return View();
        }

        public PartialViewResult NoticeDetails(string CompanyId, string PropertyId, string ResMemberNoticeID, bool isNew)
        {
            NoticeViewModel obj = new NoticeViewModel();
            var apiresult = new ApiResult();
            apiresult.Data = new NoticeViewModel();
            ViewBag.lstNoticeTypeTerm = clsCommon.GetNoticeTypeTermListItems();
            ViewBag.lstNoticeStatus = clsCommon.GetNoticeStatusListItems();
            if (!string.IsNullOrEmpty(ResMemberNoticeID) && !isNew)
            {
                obj.Notice.CompanyID = CompanyId;
                obj.Notice.PropertyID = PropertyId;
                obj.Notice.ResMemberNoticeID = ResMemberNoticeID;

                SearchNoticeVM input = new SearchNoticeVM();
                input.ResMemberNoticeID = ResMemberNoticeID;
                input.CompanyID = CompanyId;

                var url = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetNoticeDetailsByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    obj = JsonConvert.DeserializeObject<NoticeViewModel>(apiresult.Data.ToString());
                }

                SearchCheckInMemberVM checkInMember = new SearchCheckInMemberVM();
                checkInMember.CompanyID = CompanyId;
                checkInMember.PropertyID = PropertyId;
                checkInMember.MemberID = null;
                checkInMember.MemberName = null;
                checkInMember.RoomNo = null;
                checkInMember.RoomType = null;
                checkInMember.ReservationNo = null;
                checkInMember.Status_Term = "CheckIn";

                var checkInMemberUrl = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.CheckInMemberList);
                var checkInMemberjsonData = JsonConvert.SerializeObject(checkInMember, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(checkInMemberUrl, checkInMemberjsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    obj.SearchCheckInMemberVM = JsonConvert.DeserializeObject<List<dynamic>>(apiresult.Data.list.ToString());
                }
            }
            else
            {
                SearchCheckInMemberVM input = new SearchCheckInMemberVM();
                input.CompanyID = CompanyId;
                input.PropertyID = PropertyId;
                input.MemberID = null;
                input.MemberName = null;
                input.RoomNo = null;
                input.RoomType = null;
                input.ReservationNo = null;
                input.Status_Term = "CheckIn";

                var url = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.CheckInMemberList);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    obj.SearchCheckInMemberVM = JsonConvert.DeserializeObject<List<dynamic>>(apiresult.Data.list.ToString());
                }
            }
            return PartialView("_NoticeDetails", obj);
        }
        #endregion

        public IActionResult TicketList()
        {
            ViewBag.lstStatus = clsCommon.GetTicketStatusSelectListItems();
            return View();
        }

        public IActionResult InvoiceList()
        {
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);


            DepositLedgerReportViewModel depositalllist = new DepositLedgerReportViewModel();

            var reservatinresult = new ApiResult();

            var reserationurl = string.Format(clsCommon.GetEnumDescription(Enums.FrontDeskReportApiRequest.GetAllListforDepositLedger), startDate, endDate);
            //string concatProjectTerm = string.Concat(startDate, endDate);
            //var reserationData = JsonConvert.SerializeObject(concatProjectTerm, Newtonsoft.Json.Formatting.Indented);
            reservatinresult = CommonService.CallWebAPIMethod(reserationurl, null, clsCommon.GetEnumDescription(Enums.MethodType.Get));
            if (reservatinresult.Success)
            {
                depositalllist = JsonConvert.DeserializeObject<DepositLedgerReportViewModel>(reservatinresult.Data.ToString());
                ViewBag.reservationList = depositalllist.reservationList;
                ViewBag.memberList = depositalllist.memberList;
                ViewBag.InvoiceList = depositalllist.InvoiceType;
               
            }
            return View();
        }
    }
}