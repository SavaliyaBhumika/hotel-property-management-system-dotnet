using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using static DBconnection.Model.OccupancyReportViewModel;

namespace APIs.Controllers
{
    [Route("api/v1/FrontDeskReport")]
    [ApiController]
    public class FrontDeskReportController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        private readonly IConfiguration _configuration;

        public FrontDeskReportController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _configuration = configuration;

        }
        #region Daily Collection Report

        [Authorize]
        [HttpPost]
        [Route("DailyCollectionReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> DailyCollectionReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.DailyCollectionReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as DailyCollectionReport;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DailyCollectionReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DailyCollectionReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Daily Income Report

        [Authorize]
        [HttpPost]
        [Route("DailyIncomeReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> DailyIncomeReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.DailyIncomeReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DailyIncomeReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DailyIncomeReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Monthly Collection Report

        [Authorize]
        [HttpPost]
        [Route("MonthlyCollectionReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> MonthlyCollectionReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.MonthlyCollectionReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MonthlyCollectionReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MonthlyCollectionReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Daily Income Report

        [Authorize]
        [HttpPost]
        [Route("MonthlyIncomeReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> MonthlyIncomeReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.MonthlyIncomeReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MonthlyIncomeReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MonthlyIncomeReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Room Reservation Chart by Room Report

        [Authorize]
        [HttpPost]
        [Route("RoomReservetionByRoomReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> RoomReservetionByRoomReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.RoomReservetionByRoomReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "RoomReservetionByRoomReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "RoomReservetionByRoomReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Reservetion Status Summary Report

        [Authorize]
        [HttpPost]
        [Route("ReservetionStatusSummaryReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> ReservetionStatusSummary(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.ReservetionStatusSummary(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ReservetionStatusSummary", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ReservetionStatusSummary", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Get All Dropdown List for Deposit Ledger

        [Authorize]
        [HttpGet]
        [Route("GetAllListforDepositLedger")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetAllListforDepositLedger(DateTime startDate, DateTime endDate)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            var companyID = clsCommon.GetCompanyId(userIdentity);
            var propertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                DepositLedgerReportViewModel depositAllList = new DepositLedgerReportViewModel();
                SearchReservationVM reserationinput = new SearchReservationVM()
                {
                    CompanyID = companyID,
                    PropertyID = propertyID,
                    PageNum = 1,
                    PageSize = 1000,
                    ReservationStatus_Term = "CheckIn,CheckOut,UnConfirmed,Confirmed,No Show,Non Arrival,Cancelled,Waiting,In House",
                    CheckInDate = startDate,
                    CheckOutDate = endDate
                };
                var reservatinList = await ReservationRepository.GetListBySearch(reserationinput);
                if (reservatinList.Success)
                {
                    depositAllList.reservationList = reservatinList.Data as List<dynamic>;
                }
                else {
                }
                SearchMemberVM memberInput = new SearchMemberVM()
                {
                    CompanyID = companyID,
                    PropertyID = propertyID,
                    PageNum = 1,
                    PageSize = 100
                };
                var memberList = await MemberRepository.GetList(memberInput);
                if (memberList.Success)
                {
                    depositAllList.memberList = memberList.Data as List<dynamic>;
                }
                SearchDepositVM depositInput = new SearchDepositVM()
                {
                    CompanyID = companyID,
                    PropertyID = propertyID,
                    PageNum = 1,
                    PageSize = 100
                };
                var depositList = await DepositRepository.GetDepositList(depositInput);
                if (depositList.Success)
                {
                    depositAllList.depositList = depositList.Data as List<DepositModel>;
                }
                SearchRoomTypeModel roomTypeInput = new SearchRoomTypeModel()
                {
                    CompanyID = companyID,
                    PropertyID = propertyID,
                };
                var roomTypeList = await RoomTypesRepository.GetRoomTypesList(roomTypeInput);
                if (roomTypeList.Success)
                {
                    depositAllList.roomType = roomTypeList.Data as List<RoomTypesModel>;
                }
                else
                {
                }
                SearchFolioInvoiceList Invoicemodel = new SearchFolioInvoiceList();
                {
                    Invoicemodel.CompanyID = companyID;
                    Invoicemodel.PropertyID = propertyID;
                }
                var InvoiceList = await FolioRepository.FolioInvoiceList(Invoicemodel);
                if (InvoiceList.Success)
                {
                    depositAllList.InvoiceType = InvoiceList.Data as List<dynamic>;
                }

                if (reservatinList.Success && memberList.Success && depositList.Success && roomTypeList.Success && InvoiceList.Success)
                {
                    result.Success = true;
                    result.Data = depositAllList;
                }
                else {
                    result.Success = false;
                    result.Message = Constants.CommonErrorMessage.InternalServerError;
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllListforDepositLedger", result.Message));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllListforDepositLedger", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Deposit Ledger Report

        [Authorize]
        [HttpPost]
        [Route("DepositLedgerReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> DepositLedgerReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.DepositLedgerReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositLedgerReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositLedgerReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Deposit All List Report

        [Authorize]
        [HttpPost]
        [Route("DepositAllListReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> DepositAllListReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.DepositAllListReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositAllListReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositAllListReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Room Monthly Chart Report

        [Authorize]
        [HttpPost]
        [Route("RoomMonthlyChartReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> RoomMonthlyChartReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.RoomMonthlyChartReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "RoomMonthlyChartReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "RoomMonthlyChartReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Reservation Chart by Room Report

        [Authorize]
        [HttpPost]
        [Route("ReservationChartbyRoomReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> ReservationChartbyRoomReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.ReservationChartbyRoomReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ReservationChartbyRoomReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ReservationChartbyRoomReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Detail Ledger Report

        [Authorize]
        [HttpPost]
        [Route("DetailLedgerReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> DetailLedgerReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.DetailLedgerReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DetailLedgerReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DetailLedgerReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Export Report To PDF

        [Authorize]
        [HttpPost]
        [Route("ExportReportToPDF")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> ExportReportToPDF(HtmlContentModel htmlContent)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                byte[] pdfArray = null;

                var url = _configuration["PDF:URL"];

                ApiResult apiresults = new ApiResult();
                var input = new HtmlContentModel();
                input.HtmlContent = Convert.ToString(htmlContent.HtmlContent);

                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);

                apiresults = CommonService.CallAPIMethodFromAPI(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                pdfArray = Convert.FromBase64String(apiresults.Data);

                if (apiresults != null)
                {
                    if (apiresults.Success)
                    {
                        result.Success = true;
                        result.Data = apiresults.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = apiresults.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ExportReportToPDF", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ExportReportToPDF", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Rent CollectionReport Report

        [Authorize]
        [HttpPost]
        [Route("RentCollectionReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> RentCollectionReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.RentCollectionReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "RentCollectionReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "RentCollectionReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Tax CollectionReport Report

        [Authorize]
        [HttpPost]
        [Route("TaxCollectionReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> TaxCollectionReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.TaxCollectionReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "TaxCollectionReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "TaxCollectionReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Deposit Refund Report

        [Authorize]
        [HttpPost]
        [Route("DepositRefundReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> DepositRefundReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.DepositRefundReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositRefundReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositRefundReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Deposit Statement Report

        [Authorize]
        [HttpPost]
        [Route("DepositStatement")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> DepositStatement(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.DepositStatement(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositStatement", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositStatement", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Occupancy Chart Report

        [Authorize]
        [HttpPost]
        [Route("OccupancyChartReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> OccupancyChartReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.OccupancyChartReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as OccupancyReportViewModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositStatement", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositStatement", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region IncomeReport  Report

        [Authorize]
        [HttpPost]
        [Route("IncomeReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> IncomeReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.IncomeReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as IncomeReportReportViewModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "IncomeReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "IncomeReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Monthly Collection Detail Report

        [Authorize]
        [HttpPost]
        [Route("MonthlyCollectionDetailReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> MonthlyCollectionDetailReport(SearchFrontDeskReport input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await FrontDeskReportRepository.MonthlyCollectionDetailReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MonthlyCollectionDetailReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MonthlyCollectionDetailReport", result.Message));
                return Ok(result);
            }
        }
        #endregion
    }
}