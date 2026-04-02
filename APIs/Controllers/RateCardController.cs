using APIs.Helpers;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace APIs.Controllers
{
    [Route("api/v1/RateCard")]
    [ApiController]
    public class RateCardController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public RateCardController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region RateCard List 

        //[Authorize]
        [HttpPost]
        [Route("GetRateCardList")]
        [RoleCheck(MenuName = Constants.MenuName.RateCardSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetRateCardList(SearchRateCardVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RateCardRepository.GetRateCardList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region RateCard Insert

        //[Authorize]
        [HttpPost]
        [Route("InsertRateCard")]
        [RoleCheck(MenuName = Constants.MenuName.RateCardSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertRateCard([FromForm] RateCardModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CreatedBy))
                {
                    input.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await RateCardRepository.InsertRateCard(input);

                if (spResult != null)
                {
                    string RateCardID;

                    if (spResult.Success)
                    {
                        RateCardID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(RateCardID))
                        {
                            input.RateID = RateCardID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region RateCard Update

        //  [Authorize]
        [HttpPost]
        [Route("UpdateRateCard")]
        [RoleCheck(MenuName = Constants.MenuName.RateCardSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateRateCard([FromForm] RateCardModel inputModel)
        {
            try
            {
                // var input = new PropertyResultVM();
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.UpdatedBy))
                {
                    inputModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await RateCardRepository.UpdateRateCard(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.RateID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region RateCard Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteRateCard")]
        [RoleCheck(MenuName = Constants.MenuName.RateCardSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteRateCard(String RateCardId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await RateCardRepository.DeleteRateCard(RateCardId, updateLog);
                SearchRateCardDetailVM ratecarddetails = new SearchRateCardDetailVM();
                ratecarddetails.RateID = RateCardId;
                SearchRateServiceVM ratecardservice = new SearchRateServiceVM();
                ratecardservice.RateID = RateCardId;
                var spResultratedetails = await RateCardDetailRepository.DeleteRateCardDetail(ratecarddetails, updateLog);
                var spResultrateservice = await RateServicesRepository.DeleteRateService(ratecardservice, updateLog);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Get RateCard By Id 

        //[Authorize]
        [HttpPost]
        [Route("GetRateCardByID")]
        public async Task<ActionResult<ApiResult>> GetRateCardByID(SearchRateCardVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RateCardRepository.GetRateCardByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new RateCardModel() : spResult.Data as RateCardModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region InsertRatecardDetail
        [HttpPost]
        [Route("InsertRatecardDetail")]
        [RoleCheck(MenuName = Constants.MenuName.RateCardSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertRatecardDetail([FromForm] RateCardViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            string loginUserID = clsCommon.GetLogInUserId(userIdentity);
            string companyID = clsCommon.GetCompanyId(userIdentity);

            if (string.IsNullOrEmpty(input.ratecard.CreatedBy))
            {
                input.ratecard.CreatedBy = loginUserID;
            }

            if (string.IsNullOrEmpty(input.ratecard.CompanyID))
            {
                input.ratecard.CompanyID = companyID;
            }

            input.ratecard.IsActive = true;
            input.ratecard.RateType_Term = "Room Rate";

            var spResult = await RateCardRepository.InsertRateCard(input.ratecard);

            if (spResult != null)
            {
                if (spResult.Success)
                {
                    input.ratecard.RateID = spResult.Data;
                    result.Data = input.ratecard.RateID;
                    result.Message = Constants.RateCardMessage.RateCardInsertSuccess;

                    foreach (var item in input.roomtypelist)
                    {
                        if (item.IsRatedetails)
                        {
                            RateCardDetailModel ratecarddetail = new RateCardDetailModel();
                            ratecarddetail.RateID = input.ratecard.RateID;
                            ratecarddetail.CompanyID = item.CompanyID;
                            ratecarddetail.PropertyID = item.PropertyID;
                            ratecarddetail.AssociationID = item.RoomTypeID;
                            ratecarddetail.AssociationType_Term = item.RoomTypeName;
                            ratecarddetail.DepositAmt = item.TotalDeposit;
                            ratecarddetail.RackRate = item.RackRate;
                            ratecarddetail.RackRateGST = item.RackRateGST;
                            ratecarddetail.FoodAmt = item.FoodRate;
                            ratecarddetail.FoodChargeGST = item.FoodRateGST;
                            ratecarddetail.ExtraServiceAmt = item.ExtraService;
                            ratecarddetail.ExtraServiceGST = item.ExtraServiceGST;
                            ratecarddetail.TotalAmt = item.TotalRate;
                            await RateCardDetailRepository.InsertRateCardDetail(ratecarddetail);
                        }
                    }

                    foreach (var item in input.rateservicelist)
                    {
                        item.CompanyID = input.ratecard.CompanyID;
                        item.CreatedBy = loginUserID;
                        item.CreatedOn = DateTime.Now;
                        item.UpdatedBy = loginUserID;
                        item.UpdatedOn = DateTime.Now;
                        item.IsActive = true;
                        item.PropertyID = input.ratecard.PropertyID;
                        item.RateID = input.ratecard.RateID;
                        item.PostingFrequencyType_Term = input.ratecard.PostingFrequency_Term;
                        await RateServicesRepository.InsertRateService(item);
                    }

                    result.Success = true;
                    result.Data = spResult.Data;
                }
                else
                {
                    result.Success = false;
                    result.Message = spResult.Message;
                    //result.Message = spResult.Message;
                }
            }
            return result;
        }

        #endregion

        #region UpdateRatecardDetail
        [HttpPost]
        [Route("UpdateRatecardDetail")]
        [RoleCheck(MenuName = Constants.MenuName.RateCardSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> UpdateRatecardDetail([FromForm] RateCardViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                string loginUserID = clsCommon.GetLogInUserId(userIdentity);
                string companyID = clsCommon.GetCompanyId(userIdentity);

                if (string.IsNullOrEmpty(input.ratecard.UpdatedBy))
                {
                    input.ratecard.UpdatedBy = loginUserID;
                }

                if (string.IsNullOrEmpty(input.ratecard.CompanyID))
                {
                    input.ratecard.CompanyID = companyID;
                }

                input.ratecard.IsActive = true;
                input.ratecard.RateType_Term = "Room Rate";

                var spResult = await RateCardRepository.UpdateRateCard(input.ratecard);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Data = input.ratecard.RateID;
                        result.Message = Constants.RateCardMessage.RateCardUpdateSuccess;
                        result.Success = true;
                        result.Data = spResult.Data;

                        foreach (var item in input.ratedetaillist)
                        {
                            if (item.IsRatedetails)
                            {
                                RateCardDetailModel ratecarddetail = new RateCardDetailModel();
                                ratecarddetail.RateID = input.ratecard.RateID;
                                ratecarddetail.RateDetailID = item.RateDetailID;
                                ratecarddetail.CompanyID = item.CompanyID;
                                ratecarddetail.PropertyID = item.PropertyID;
                                ratecarddetail.AssociationID = item.AssociationID;
                                ratecarddetail.AssociationType_Term = item.AssociationType_Term;
                                ratecarddetail.DepositAmt = item.DepositAmt;
                                ratecarddetail.RackRate = item.RackRate;
                                ratecarddetail.RackRateGST = item.RackRateGST;
                                ratecarddetail.FoodAmt = item.FoodAmt;
                                ratecarddetail.FoodChargeGST = item.FoodChargeGST;
                                ratecarddetail.ExtraServiceAmt = item.ExtraServiceAmt;
                                ratecarddetail.ExtraServiceGST = item.ExtraServiceGST;
                                ratecarddetail.TotalAmt = item.TotalAmt;
                                ratecarddetail.UpdateLog = item.UpdateLog;
                                await RateCardDetailRepository.UpdateRateCardDetail(ratecarddetail);

                                var itemToRemove = input.roomtypelist.SingleOrDefault(r => r.RoomTypeID == item.AssociationID);
                                if (itemToRemove != null)
                                {
                                    input.roomtypelist.Remove(itemToRemove);
                                }
                            }
                            else
                            {
                                var deleteDetail = await RateCardDetailRepository.CheckReservationStatusandDeleteRateCardDetail(item.RateDetailID, item.UpdateLog);
                                if (deleteDetail != null)
                                {
                                    if (!deleteDetail.Success)
                                    {
                                        result.Success = false;
                                        result.Message = "This Room Type has Active Reservation";
                                    }
                                }
                            }
                        }

                        foreach (var item in input.roomtypelist)
                        {
                            if (item.IsRatedetails)
                            {
                                RateCardDetailModel ratecarddetail = new RateCardDetailModel();
                                ratecarddetail.RateID = input.ratecard.RateID;
                                ratecarddetail.CompanyID = input.ratecard.CompanyID;
                                ratecarddetail.PropertyID = input.ratecard.PropertyID;
                                ratecarddetail.AssociationID = item.RoomTypeID;
                                ratecarddetail.AssociationType_Term = item.RoomTypeName;
                                ratecarddetail.DepositAmt = item.TotalDeposit;
                                ratecarddetail.RackRate = item.RackRate;
                                ratecarddetail.RackRateGST = item.RackRateGST;
                                ratecarddetail.FoodAmt = item.FoodRate;
                                ratecarddetail.FoodChargeGST = item.FoodRateGST;
                                ratecarddetail.ExtraServiceAmt = item.ExtraService;
                                ratecarddetail.ExtraServiceGST = item.ExtraServiceGST;
                                ratecarddetail.TotalAmt = item.TotalRate;
                                await RateCardDetailRepository.InsertRateCardDetail(ratecarddetail);
                            }
                        }

                        SearchRateServiceVM rateservice = new SearchRateServiceVM();
                        rateservice.RateID = input.ratecard.RateID;
                        rateservice.CompanyID = input.ratecard.CompanyID;
                        rateservice.PropertyID = input.ratecard.PropertyID;
                        rateservice.PageNum = 1;
                        rateservice.PageSize = 1000;
                        var serviceList = await RateServicesRepository.GetRateServiceList(rateservice);
                        var rateServiceList = serviceList.Data as List<RateServicesModel>;

                        foreach (var item in input.rateservicelist)
                        {
                            if (item.israteservices)
                            {
                                item.CompanyID = input.ratecard.CompanyID;
                                item.CreatedBy = loginUserID;
                                item.CreatedOn = DateTime.Now;
                                item.UpdatedBy = loginUserID;
                                item.UpdatedOn = DateTime.Now;
                                item.IsActive = true;
                                item.PropertyID = input.ratecard.PropertyID;
                                item.RateID = input.ratecard.RateID;
                                item.PostingFrequencyType_Term = input.ratecard.PostingFrequency_Term;
                                await RateServicesRepository.UpdateRateService(item);

                                var itemToRemove = rateServiceList.SingleOrDefault(r => r.RateServiceID == item.RateServiceID);
                                if (itemToRemove != null)
                                {
                                    rateServiceList.Remove(itemToRemove);
                                }
                            }
                            else
                            {
                                item.CompanyID = input.ratecard.CompanyID;
                                item.CreatedBy = loginUserID;
                                item.CreatedOn = DateTime.Now;
                                item.UpdatedBy = loginUserID;
                                item.UpdatedOn = DateTime.Now;
                                item.IsActive = true;
                                item.PropertyID = input.ratecard.PropertyID;
                                item.RateID = input.ratecard.RateID;
                                item.PostingFrequencyType_Term = input.ratecard.PostingFrequency_Term;
                                await RateServicesRepository.InsertRateService(item);
                            }
                        }

                        if (rateServiceList.Count > 0)
                        {
                            foreach (var item in rateServiceList)
                            {
                                SearchRateServiceVM service = new SearchRateServiceVM();
                                service.RateServiceID = item.RateServiceID;
                                await RateServicesRepository.DeleteRateService(service,input.ratecard.UpdateLog);

                            }
                        }
                    }
                    else
                    {
                        //result.Message = spResult.Message;
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHKPTicketByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Insert Service RateCard
        [Authorize]
        [HttpPost]
        [Route("InsertServiceRateCard")]
        [RoleCheck(MenuName = Constants.MenuName.ServicePackageSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertServiceRateCard([FromForm] RateCardViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            string loginUserID = clsCommon.GetLogInUserId(userIdentity);
            string companyID = clsCommon.GetCompanyId(userIdentity);

            if (string.IsNullOrEmpty(input.ratecard.CreatedBy))
            {
                input.ratecard.CreatedBy = loginUserID;
            }

            if (string.IsNullOrEmpty(input.ratecard.CompanyID))
            {
                input.ratecard.CompanyID = companyID;
            }

            input.ratecard.IsActive = true;
            input.ratecard.RateType_Term = "Service Package";
            input.ratecard.IsAvailableOnIRS = false;
            input.ratecard.IsWithServices = true;

            var spResult = await RateCardRepository.InsertRateCard(input.ratecard);

            if (spResult != null)
            {
                if (spResult.Success)
                {
                    input.ratecard.RateID = spResult.Data;
                    result.Data = input.ratecard.RateID;
                    result.Message = Constants.RateCardMessage.RateCardInsertSuccess;

                    foreach (var item in input.rateservicelist)
                    {
                        RateServicesModel rateservice = new RateServicesModel();
                        rateservice.CompanyID = input.ratecard.CompanyID;
                        rateservice.CreatedBy = loginUserID;
                        rateservice.CreatedOn = DateTime.Now;
                        rateservice.IsActive = true;
                        rateservice.ItemAmt = item.ItemAmt;
                        rateservice.GSTAmt = item.GSTAmt;
                        rateservice.ItemID = item.ItemID;
                        rateservice.PostingFrequencyType_Term = input.ratecard.PostingFrequency_Term;
                        rateservice.PropertyID = input.ratecard.PropertyID;
                        rateservice.RateID = input.ratecard.RateID;
                        rateservice.ServiceFrequencyType_Term = item.ServiceFrequencyType_Term;
                        rateservice.Qty = item.Qty;
                        rateservice.TotalAmt = item.TotalAmt;
                        var spResult1 = await RateServicesRepository.InsertRateService(rateservice);
                    }

                    result.Success = true;
                    result.Data = spResult.Data;
                }
                else
                {
                    result.Success = false;
                    result.Message = spResult.Message;
                    //result.Message = spResult.Message;
                }
            }
            return result;
        }

        #endregion

        #region Update Service RateCard
        [Authorize]
        [HttpPost]
        [Route("UpdateServiceRateCard")]
        [RoleCheck(MenuName = Constants.MenuName.ServicePackageSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateServiceRateCard([FromForm] RateCardViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };

            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            string loginUserID = clsCommon.GetLogInUserId(userIdentity);
            string companyID = clsCommon.GetCompanyId(userIdentity);

            if (string.IsNullOrEmpty(input.ratecard.CreatedBy))
            {
                input.ratecard.CreatedBy = loginUserID;
            }

            if (string.IsNullOrEmpty(input.ratecard.CompanyID))
            {
                input.ratecard.CompanyID = companyID;
            }

            input.ratecard.IsActive = true;
            input.ratecard.RateType_Term = "Service Package";
            input.ratecard.IsAvailableOnIRS = false;
            input.ratecard.IsWithServices = true;

            var spResult = await RateCardRepository.UpdateRateCard(input.ratecard);

            if (spResult != null)
            {
                if (spResult.Success)
                {
                    result.Data = input.ratecard.RateID;
                    result.Message = Constants.RateCardMessage.RateCardInsertSuccess;

                    SearchRateServiceVM rateserviceSearch = new SearchRateServiceVM();
                    rateserviceSearch.RateID = input.ratecard.RateID;
                    rateserviceSearch.CompanyID = input.ratecard.CompanyID;
                    rateserviceSearch.PropertyID = input.ratecard.PropertyID;
                    rateserviceSearch.PageNum = 1;
                    rateserviceSearch.PageSize = 1000;
                    var serviceList = await RateServicesRepository.GetRateServiceList(rateserviceSearch);
                    var rateServiceList = serviceList.Data as List<RateServicesModel>;

                    foreach (var item in input.rateservicelist)
                    {
                        RateServicesModel rateservice = new RateServicesModel();
                        if (item.israteservices)
                        {
                            rateservice.CompanyID = input.ratecard.CompanyID;
                            rateservice.RateServiceID = item.RateServiceID;
                            rateservice.CreatedBy = loginUserID;
                            rateservice.CreatedOn = DateTime.Now;
                            rateservice.IsActive = true;
                            rateservice.ItemAmt = item.ItemAmt;
                            rateservice.GSTAmt = item.GSTAmt;
                            rateservice.ItemID = item.ItemID;
                            rateservice.PostingFrequencyType_Term = input.ratecard.PostingFrequency_Term;
                            rateservice.PropertyID = input.ratecard.PropertyID;
                            rateservice.RateID = input.ratecard.RateID;
                            rateservice.ServiceFrequencyType_Term = item.ServiceFrequencyType_Term;
                            rateservice.Qty = item.Qty;
                            rateservice.TotalAmt = item.TotalAmt;
                            rateservice.UpdateLog = item.UpdateLog;
                            rateservice.IsActive = true;
                            var spResult1 = await RateServicesRepository.UpdateRateService(rateservice);

                            var itemToRemove = rateServiceList.SingleOrDefault(r => r.RateServiceID == item.RateServiceID);
                            if (itemToRemove != null)
                            {
                                rateServiceList.Remove(itemToRemove);
                            }

                        }
                        else
                        {

                            rateservice.CompanyID = input.ratecard.CompanyID;
                            rateservice.CreatedBy = loginUserID;
                            rateservice.CreatedOn = DateTime.Now;
                            rateservice.IsActive = true;
                            rateservice.ItemAmt = item.ItemAmt;
                            rateservice.GSTAmt = item.GSTAmt;
                            rateservice.ItemID = item.ItemID;
                            rateservice.PostingFrequencyType_Term = input.ratecard.PostingFrequency_Term;
                            rateservice.PropertyID = input.ratecard.PropertyID;
                            rateservice.RateID = input.ratecard.RateID;
                            rateservice.ServiceFrequencyType_Term = item.ServiceFrequencyType_Term;
                            rateservice.Qty = item.Qty;
                            rateservice.TotalAmt = item.TotalAmt;
                            var spResult2 = await RateServicesRepository.InsertRateService(rateservice);
                        }

                    }

                    if (rateServiceList.Count > 0)
                    {
                        foreach (var item in rateServiceList)
                        {
                            SearchRateServiceVM service = new SearchRateServiceVM();
                            service.RateServiceID = item.RateServiceID;
                            await RateServicesRepository.DeleteRateService(service, input.ratecard.UpdateLog);

                        }
                    }

                    result.Success = true;
                    result.Data = spResult.Data;
                }
                else
                {
                    result.Success = false;
                    result.Message = spResult.Message;
                    //result.Message = spResult.Message;
                }
            }
            return result;
        }

        #endregion

        #region RateCard Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteServiceRateCard")]
        [RoleCheck(MenuName = Constants.MenuName.ServicePackageSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteServiceRateCard(String RateCardId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };

                SearchRateServiceVM rateservice = new SearchRateServiceVM();
                rateservice.RateID = RateCardId;
                var spResult = await RateCardRepository.DeleteRateCard(RateCardId, updateLog);
                var spResult1 = await RateServicesRepository.DeleteRateService(rateservice, updateLog);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region InsertPackageDetail
        [HttpPost]
        [Route("InsertPackageDetail")]
        [RoleCheck(MenuName = Constants.MenuName.PackageSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertPackageDetail([FromForm] RateCardViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            string loginUserID = clsCommon.GetLogInUserId(userIdentity);
            string companyID = clsCommon.GetCompanyId(userIdentity);

            if (string.IsNullOrEmpty(input.ratecard.CreatedBy))
            {
                input.ratecard.CreatedBy = loginUserID;
            }

            if (string.IsNullOrEmpty(input.ratecard.CompanyID))
            {
                input.ratecard.CompanyID = companyID;
            }

            input.ratecard.IsActive = true;
            input.ratecard.RateType_Term = "Package";

            var spResult = await RateCardRepository.InsertRateCard(input.ratecard);

            if (spResult != null)
            {
                if (spResult.Success)
                {
                    input.ratecard.RateID = spResult.Data;
                    result.Data = input.ratecard.RateID;
                    result.Message = Constants.RateCardMessage.RateCardInsertSuccess;

                    foreach (var item in input.roomtypelist)
                    {
                        if (item.IsRatedetails)
                        {
                            RateCardDetailModel ratecarddetail = new RateCardDetailModel();
                            ratecarddetail.RateID = input.ratecard.RateID;
                            ratecarddetail.CompanyID = item.CompanyID;
                            ratecarddetail.PropertyID = item.PropertyID;
                            ratecarddetail.AssociationID = item.RoomTypeID;
                            ratecarddetail.AssociationType_Term = item.RoomTypeName;
                            ratecarddetail.DepositAmt = item.TotalDeposit;
                            ratecarddetail.RackRate = item.RackRate;
                            ratecarddetail.RackRateGST = item.RackRateGST;
                            ratecarddetail.FoodAmt = item.FoodRate;
                            ratecarddetail.FoodChargeGST = item.FoodRateGST;
                            ratecarddetail.ExtraServiceAmt = item.ExtraService;
                            ratecarddetail.ExtraServiceGST = item.ExtraServiceGST;
                            ratecarddetail.TotalAmt = item.TotalRate;
                            await RateCardDetailRepository.InsertRateCardDetail(ratecarddetail);
                        }
                    }

                    foreach (var item in input.rateservicelist)
                    {
                        item.CompanyID = input.ratecard.CompanyID;
                        item.CreatedBy = loginUserID;
                        item.CreatedOn = DateTime.Now;
                        item.UpdatedBy = loginUserID;
                        item.UpdatedOn = DateTime.Now;
                        item.IsActive = true;
                        item.PropertyID = input.ratecard.PropertyID;
                        item.RateID = input.ratecard.RateID;
                        item.PostingFrequencyType_Term = input.ratecard.PostingFrequency_Term;
                        await RateServicesRepository.InsertRateService(item);
                    }

                    result.Success = true;
                    result.Data = spResult.Data;
                }
                else
                {
                    //result.Message = spResult.Message;
                }
            }
            return result;
        }

        #endregion

        #region UpdatePackageDetail
        [HttpPost]
        [Route("UpdatePackageDetail")]
        public async Task<ActionResult<ApiResult>> UpdatePackageDetail([FromForm] RateCardViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };

            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            string loginUserID = clsCommon.GetLogInUserId(userIdentity);
            string companyID = clsCommon.GetCompanyId(userIdentity);

            if (string.IsNullOrEmpty(input.ratecard.UpdatedBy))
            {
                input.ratecard.UpdatedBy = loginUserID;
            }

            if (string.IsNullOrEmpty(input.ratecard.CompanyID))
            {
                input.ratecard.CompanyID = companyID;
            }

            input.ratecard.IsActive = true;
            input.ratecard.RateType_Term = "Package";

            var spResult = await RateCardRepository.UpdateRateCard(input.ratecard);

            if (spResult != null)
            {
                if (spResult.Success)
                {
                    result.Data = input.ratecard.RateID;
                    result.Message = Constants.RateCardMessage.RateCardUpdateSuccess;


                    SearchRateServiceVM rateservice = new SearchRateServiceVM();
                    rateservice.RateID = input.ratecard.RateID;
                    await RateServicesRepository.DeleteRateService(rateservice, input.ratecard.UpdateLog);

                    //foreach (var item in input.itemlist)
                    //{
                    //    if (item.israteservices)
                    //    {
                    //        RateServicesModel rateservice = new RateServicesModel();
                    //        rateservice.CompanyID = item.CompanyID;
                    //        rateservice.CreatedBy = loginUserID;
                    //        rateservice.CreatedOn = DateTime.Now;
                    //        rateservice.IsActive = true;
                    //        rateservice.Qty = 1;
                    //        rateservice.ItemAmt = item.SalesPrice;
                    //        rateservice.GSTAmt = item.TAX;
                    //        rateservice.TotalAmt = item.SalesPrice + item.TAX;
                    //        rateservice.ItemID = item.ItemID;
                    //        rateservice.PostingFrequencyType_Term = item.PostingFrequency;
                    //        rateservice.PropertyID = item.PropertyID;
                    //        rateservice.RateID = input.ratecard.RateID;
                    //        rateservice.ServiceFrequencyType_Term = item.ServiceFrequency;
                    //        var spResult1 = await RateServicesRepository.InsertRateService(rateservice);
                    //    }
                    //}

                    foreach (var item in input.roomtypelist)
                    {
                        if (item.IsRatedetails)
                        {
                            RateCardDetailModel ratecarddetail = new RateCardDetailModel();
                            ratecarddetail.RateID = input.ratecard.RateID;
                            ratecarddetail.CompanyID = item.CompanyID;
                            ratecarddetail.PropertyID = item.PropertyID;
                            ratecarddetail.AssociationID = item.RoomTypeID;
                            ratecarddetail.AssociationType_Term = item.RoomTypeName;
                            ratecarddetail.DepositAmt = item.TotalDeposit;
                            ratecarddetail.RackRate = item.RackRate;
                            ratecarddetail.RackRateGST = item.RackRateGST;
                            ratecarddetail.FoodAmt = item.FoodRate;
                            ratecarddetail.FoodChargeGST = item.FoodRateGST;
                            ratecarddetail.ExtraServiceAmt = item.ExtraService;
                            ratecarddetail.ExtraServiceGST = item.ExtraServiceGST;
                            ratecarddetail.TotalAmt = item.TotalRate;
                            await RateCardDetailRepository.InsertRateCardDetail(ratecarddetail);
                        }
                    }

                    foreach (var item in input.ratedetaillist)
                    {
                        if (item.IsRatedetails)
                        {
                            RateCardDetailModel ratecarddetail = new RateCardDetailModel();
                            ratecarddetail.RateID = input.ratecard.RateID;
                            ratecarddetail.RateDetailID = item.RateDetailID;
                            ratecarddetail.CompanyID = item.CompanyID;
                            ratecarddetail.PropertyID = item.PropertyID;
                            ratecarddetail.AssociationID = item.AssociationID;
                            ratecarddetail.AssociationType_Term = item.AssociationType_Term;
                            ratecarddetail.DepositAmt = item.DepositAmt;
                            ratecarddetail.RackRate = item.RackRate;
                            ratecarddetail.RackRateGST = item.RackRateGST;
                            ratecarddetail.FoodAmt = item.FoodAmt;
                            ratecarddetail.FoodChargeGST = item.FoodChargeGST;
                            ratecarddetail.ExtraServiceAmt = item.ExtraServiceAmt;
                            ratecarddetail.ExtraServiceGST = item.ExtraServiceGST;
                            ratecarddetail.TotalAmt = item.TotalAmt;
                            await RateCardDetailRepository.UpdateRateCardDetail(ratecarddetail);
                        }
                    }

                    foreach (var item in input.rateservicelist)
                    {
                        item.CompanyID = input.ratecard.CompanyID;
                        item.CreatedBy = loginUserID;
                        item.CreatedOn = DateTime.Now;
                        item.UpdatedBy = loginUserID;
                        item.UpdatedOn = DateTime.Now;
                        item.IsActive = true;
                        item.PropertyID = input.ratecard.PropertyID;
                        item.RateID = input.ratecard.RateID;
                        item.PostingFrequencyType_Term = input.ratecard.PostingFrequency_Term;
                        await RateServicesRepository.InsertRateService(item);
                    }
                    //foreach (var item in input.rateservicelist)
                    //{
                    //    if (item.israteservices)
                    //    {
                    //        RateServicesModel rateservice = new RateServicesModel();
                    //        rateservice.CompanyID = item.CompanyID;
                    //        rateservice.UpdatedBy = loginUserID;
                    //        rateservice.UpdatedOn = DateTime.Now;
                    //        rateservice.TotalAmt = item.ItemAmt + item.GSTAmt;
                    //        rateservice.ItemAmt = item.ItemAmt;
                    //        rateservice.GSTAmt = item.GSTAmt;
                    //        rateservice.ItemID = item.ItemID;
                    //        rateservice.PostingFrequencyType_Term = item.PostingFrequencyType_Term;
                    //        rateservice.PropertyID = item.PropertyID;
                    //        rateservice.RateID = input.ratecard.RateID;
                    //        rateservice.RateServiceID = item.RateServiceID;
                    //        rateservice.ServiceFrequencyType_Term = item.ServiceFrequencyType_Term;
                    //        var spResult1 = await RateServicesRepository.UpdateRateService(rateservice);
                    //    }
                    //}

                    result.Success = true;
                    result.Data = spResult.Data;
                }
                else
                {
                    //result.Message = spResult.Message;
                }
            }
            return result;
        }

        #endregion
        #region RateCard List Dropdown

        //[Authorize]
        [HttpPost]
        [Route("GetRateCardListDDL")]
        public async Task<ActionResult<ApiResult>> GetRateCardListDDL(SearchRateCardVM input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RateCardRepository.GetRateCardList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

    }
}