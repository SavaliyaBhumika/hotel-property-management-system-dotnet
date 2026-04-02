using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using APIs.Services;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace APIs.Areas.Mobile.Controllers
{
    [ApiController]
    [Route("Mobile/api/v1/[controller]")]
    public class MemberController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;



        public MemberController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, IAmazonS3Service amazonS3Service, IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration, IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _amazonS3Service = amazonS3Service;
            _documentUploadPathConfiguration = documentUploadPathConfiguration.Value;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;
        }


        #region Member Bank Detail
        [HttpPost]
        [Route("BankDetailEdit")]
        public async Task<ActionResult<ApiResult>> BankDetailEdit(MemBankDetailModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.InternalServerError
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID =string.IsNullOrEmpty (input.CompanyID )? clsCommon.GetCompanyId(userIdentity): input.CompanyID;
                input.UpdatedBy =string.IsNullOrEmpty (input.UpdatedBy)?  clsCommon.GetLogInUserId(userIdentity): input.UpdatedBy;
                input.UpdatedOn = DateTime.Now;

                var spResult = await MemBankDetailRepository.Update(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = new { };
                        result.StatusCode = 1;
                        result.Message = Constants.CommonErrorMessage.RecordUpdate;
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = new { };
                        result.StatusCode = 0;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", ex.Message));
                return Ok(result);
            }
        }

        [HttpPost]
        [Route("GetMemBankDetailByID")]
        public async Task<ActionResult<ApiResult>> GetMemBankDetailByID(string memberId)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await MemBankDetailRepository.GetByID(memberId);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = new { BankDetail = spResult.Data };
                        result.StatusCode = 1;
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = new { };
                        result.StatusCode = 0;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Member Document

        #endregion


        #region HouseKeeping_Schedule
        [HttpPost]
        [Route("HouseKeepingSchedule")]
        public async Task<ActionResult<ApiResult>> HouseKeepingSchedule(SearchHousekeepingRoomComparisionVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await HkpWidgetRepository.hkpScheduleHousekeepingRoommobile(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        //var Scheduled = spResult.Data[1].List<dynamic>();
                        HousekeepingRoomMobileVM hkpdata = spResult.Data as HousekeepingRoomMobileVM;
                        List<string> KeyList = new List<string>();
                        List<string> ValueList = new List<string>();
                        foreach (var Data in hkpdata.Scheduledate[0])
                        {
                            KeyList.Add(Data.Key);
                            ValueList.Add(Data.Value);
                        }


                        result.Success = true;
                        var headerData = KeyList;
                        var roomdata = hkpdata.Scheduledate[0];

                        var masterHouseKeepingScheduleRes = new List<HouseKeepingScheduleRes>();
                        for(var i=0; i< headerData.Count; i++)
                        {
                            if(i != 0)
                            {
                                var mHouseKeepingScheduleRes = new HouseKeepingScheduleRes();
                                mHouseKeepingScheduleRes.Date = headerData[i];
                                mHouseKeepingScheduleRes.Type = ValueList[i];
                                masterHouseKeepingScheduleRes.Add(mHouseKeepingScheduleRes);
                            }
                           
                        }

                        result.Data = new
                        {
                            masterHouseKeepingScheduleRes,
                            hkpdata.HousekeeperName
                        };
                            
                           
                       // result.Data = spResult.Data == null ? new List<dynamic>() : spResult.Data as List<dynamic>;
                        result.Message = Constants.CommonErrorMessage.RecordMessage;
                    }
                    else
                    {
                        result.Data = new { };
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "HouseKeepingSchedule", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "HouseKeepingSchedule", result.Message));
                result.Data = new { };
                return Ok(result);
            }
        }
        #endregion

        #region MobileNotice
        [HttpPost]
        [Route("GetNoticeList")]
        public async Task<ActionResult<ApiResult>> GetNoticeList(SearchNoticeVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

           // input.CompanyID = clsCommon.GetCompanyId(userIdentity);
           // input.PropertyID = clsCommon.GetPropertyId(userIdentity);

           // input.ReservationNo = string.IsNullOrEmpty(Request.Form["ReservationNo"].FirstOrDefault()) ? null : Request.Form["ReservationNo"].FirstOrDefault();
           // input.RoomNo = string.IsNullOrEmpty(Request.Form["RoomNo"].FirstOrDefault()) ? null : Request.Form["RoomNo"].FirstOrDefault();
           // input.ReservationID = string.IsNullOrEmpty(Request.Form["ReservationID"].FirstOrDefault()) ? null : Request.Form["ReservationID"].FirstOrDefault();

            //if (!string.IsNullOrEmpty(Request.Form["draw"]))
            //{
            //    var draw = Request.Form["draw"].FirstOrDefault();
            //}

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ResMemberNoticeRepository.GetListBySearch(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetNoticeList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetNoticeList", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region MobileInsertNotice
        [HttpPost]
        [Route("InsertNotice")]
        public async Task<ActionResult<ApiResult>> InsertNotice(NoticeViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.Notice.CompanyID))
                {
                    input.Notice.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.Notice.PropertyID))
                {
                    input.Notice.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.Notice.NoticeIssue_Term))
                {
                    input.Notice.NoticeIssue_Term = "User";
                }

                if (string.IsNullOrEmpty(input.Notice.Status_Term))
                {
                    input.Notice.Status_Term = "Open";
                }
                var spResult = await ResMemberNoticeRepository.Insert(input);

                if (spResult != null)
                {
                    string noticeID;

                    if (spResult.Success)
                    {
                        noticeID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(noticeID))
                        {
                            input.Notice.ResMemberNoticeID = noticeID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertNotice", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertNotice", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
          
        }
        #endregion

        #region Invoice
        [HttpPost]
        [Route("GetInvoiceByID")]
        public async Task<ActionResult<ApiResult>> GetInvoiceByID(SearchFolioInvoiceList input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await FolioRepository.FolioMonthlyConsolidateInvoice(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        FolioConsolidateInvoiceViewModel folioConsolidateInvoiceViewModel = new FolioConsolidateInvoiceViewModel();
                        folioConsolidateInvoiceViewModel = spResult.Data;

                        StringBuilder template = new StringBuilder();
                        string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
                        string emailTemplatePath = string.Format("{0}/{1}", webRootPath, "EmailTemplate");
                        string templateFile = string.Empty;

                        templateFile = string.Format("{0}/{1}", emailTemplatePath, "FolioInvoiceConsolidateIInvoiceTemplate.html");

                        using (StreamReader reader = System.IO.File.OpenText(templateFile))
                        {
                            template.Append(reader.ReadToEnd());
                        }

                        byte[] pdfArray = GeneratePdf(template, folioConsolidateInvoiceViewModel);

                        if (pdfArray != null)
                        {
                            result.Success = true;
                            result.Data = new {
                                InvoicePDF = pdfArray
                            };
                            result.StatusCode = 1;
                        }
                        else
                        {
                            result.Success = false;
                            result.Data = new { };
                            result.StatusCode = 0;
                            result.Message = "Invoice PDF not Generated.";
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetInvoiceByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetInvoiceByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        private byte[] GeneratePdf(StringBuilder template, FolioConsolidateInvoiceViewModel folioConsolidateInvoiceViewModel)
        {

            template.Replace("$INVOICENO$", folioConsolidateInvoiceViewModel.InvoiceDetail.InvoiceNo);
            template.Replace("$INVOICEDATE$", Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.InvoiceDate));
            template.Replace("$ROOMNO$", folioConsolidateInvoiceViewModel.InvoiceDetail.RoomNo);
            template.Replace("$ROOMTYPE$", folioConsolidateInvoiceViewModel.InvoiceDetail.RoomTypeName);
            template.Replace("$PERIODDATE$", String.Concat(Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.PeriodStartDate), "-", Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.PeriodEndDate)));
            template.Replace("$DAYS$", Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.TotalNights));

            template.Replace("$COMPANY$", folioConsolidateInvoiceViewModel.InvoiceDetail.CompanyName);
            template.Replace("$ADDRESS1$", folioConsolidateInvoiceViewModel.InvoiceDetail.Add1);
            string ADD2 = String.Concat(folioConsolidateInvoiceViewModel.InvoiceDetail.Add2, string.IsNullOrEmpty(folioConsolidateInvoiceViewModel.InvoiceDetail.Add2) ? "" : " ",
                                        folioConsolidateInvoiceViewModel.InvoiceDetail.LandMark, string.IsNullOrEmpty(folioConsolidateInvoiceViewModel.InvoiceDetail.LandMark) ? "" : " ",
                                        folioConsolidateInvoiceViewModel.InvoiceDetail.City, string.IsNullOrEmpty(folioConsolidateInvoiceViewModel.InvoiceDetail.City) ? "" : " ",
                                        folioConsolidateInvoiceViewModel.InvoiceDetail.ZipCode, string.IsNullOrEmpty(folioConsolidateInvoiceViewModel.InvoiceDetail.ZipCode) ? "" : " ",
                                        folioConsolidateInvoiceViewModel.InvoiceDetail.State);

            template.Replace("$ADDRESS2$", ADD2);
            template.Replace("$GSTNO$", folioConsolidateInvoiceViewModel.InvoiceDetail.GSTNo);

            template.Replace("$GUESTNAME$", folioConsolidateInvoiceViewModel.InvoiceDetail.DisplayName);
            template.Replace("$GUESTADDRESS1$", folioConsolidateInvoiceViewModel.InvoiceDetail.MemberAddress);
            template.Replace("$GUESTGST$", "");

            StringBuilder invoiceData = new StringBuilder();
            StringBuilder creditData = new StringBuilder();
            var chargeTotal = 0.00;

            for (var j = 0; j < folioConsolidateInvoiceViewModel.AmtDetail.Count; j++)
            {
                if (folioConsolidateInvoiceViewModel.AmtDetail[j].Charge != null)
                {
                    invoiceData.Append("<tr>");
                    invoiceData.Append("<td width='60%' class='left-margin'>" + folioConsolidateInvoiceViewModel.AmtDetail[j].Status_Term + "</td>");
                    invoiceData.Append("<td width='20%' class='text-right'>" + folioConsolidateInvoiceViewModel.AmtDetail[j].Charge + "</td>");
                    invoiceData.Append("<td width='20%' class='text-right'>" + folioConsolidateInvoiceViewModel.AmtDetail[j].Charge + "</td>");
                    invoiceData.Append("</tr>");
                    chargeTotal = Convert.ToDouble(Convert.ToDecimal(chargeTotal) + Convert.ToDecimal(folioConsolidateInvoiceViewModel.AmtDetail[j].Charge));
                }
                else
                {
                    creditData.Append("<tr>");
                    creditData.Append("<td width='60%' class='left-margin'>" + folioConsolidateInvoiceViewModel.AmtDetail[j].Status_Term + "</td>");
                    creditData.Append("<td width='20%' class='text-right'>-" + folioConsolidateInvoiceViewModel.AmtDetail[j].Credit + "</td>");
                    creditData.Append("<td width='20%' class='text-right'>-" + folioConsolidateInvoiceViewModel.AmtDetail[j].Credit + "</td>");
                    creditData.Append("</tr>");
                    chargeTotal = Convert.ToDouble(Convert.ToDecimal(chargeTotal) - Convert.ToDecimal(folioConsolidateInvoiceViewModel.AmtDetail[j].Credit));
                }
            }
            invoiceData.Append(creditData);
            template.Replace("$INVOICEDATA$", Convert.ToString(invoiceData));
            template.Replace("$CHARGETOTAL$", Convert.ToString(chargeTotal));

            StringBuilder taxData = new StringBuilder();
            var taxTotal = 0.00;
            for (var k = 0; k < folioConsolidateInvoiceViewModel.TaxDetail.Count; k++)
            {
                taxData.Append("<tr>");
                taxData.Append("<td class='left-margin'>" + folioConsolidateInvoiceViewModel.TaxDetail[k].AccountName + "</td>");
                taxData.Append("<td class='text-right'>" + folioConsolidateInvoiceViewModel.TaxDetail[k].Rate + "</td>");
                taxData.Append("<td class='text-right'>" + folioConsolidateInvoiceViewModel.TaxDetail[k].TAX + "</td>");
                taxData.Append("</tr>");
                taxTotal = Convert.ToDouble(Convert.ToDecimal(taxTotal) + Convert.ToDecimal(folioConsolidateInvoiceViewModel.TaxDetail[k].TAX));
            }
            template.Replace("$GSTDATA$", Convert.ToString(taxData));
            template.Replace("$GSTTOTAL$", Convert.ToString(taxTotal));


            
            decimal GrandTotal = Convert.ToDecimal(chargeTotal) + Convert.ToDecimal(taxTotal);

            template.Replace("$GRANDTOTAL$", Convert.ToString(GrandTotal.ToString("0.00")));


            byte[] pdfArray = null;

            var url = _configuration["PDF:URL"];

            ApiResult apiresults = new ApiResult();
            var input = new HtmlContentModel();
            input.HtmlContent = Convert.ToString(template);

            var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);

            apiresults = CommonService.CallAPIMethodFromAPI(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            pdfArray = Convert.FromBase64String(apiresults.Data);

            //DateTime invoiceDate = DateTime.ParseExact(Convert.ToString(invoiceList[i].InvoiceDate), "dd-MM-yyyy hh.mm.ss", CultureInfo.InvariantCulture);
            return pdfArray;
        }
    }
}