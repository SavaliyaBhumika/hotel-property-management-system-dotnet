using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using APIs.Services;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;

namespace APIs.Controllers.mobile
{
    [ApiController]
    [Route("Mobile/api/v1/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;


        public LoginController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, IAmazonS3Service amazonS3Service, IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _amazonS3Service = amazonS3Service;
            _documentUploadPathConfiguration = documentUploadPathConfiguration.Value;
        }


        [HttpPost]
        [Route("checklogindetails")]
        public async Task<ActionResult<ApiResult>> checklogindetails(string mobileNo)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await MemberRepository.GetMemberDetailsByIDUsingMobileno(mobileNo);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        MobileLogindetails memberDetail = spResult.Data;
                        Random generator = new Random();
                        int OTPNumber = generator.Next(1000, 9999);
                        LoginResultVM userLoginResult = new LoginResultVM()
                        {
                            UserID = memberDetail.MemberID,
                            CompanyID = memberDetail.CompanyID,
                            UserName = memberDetail.DisplayName,
                            EMail = memberDetail.EMail,
                            DefaultPropertyID = memberDetail.PropertyID
                        };
                        userLoginResult.ExpiresIn = Constants.TOKEN_EXPIRES_IN;
                        var tokenString = GenerateJSONWebToken(userLoginResult);

                        result.Success = true;
                        result.StatusCode = 1;
                        result.Data = new
                        {
                            OTP = OTPNumber,
                            Token = tokenString,
                            Logindetails = memberDetail,

                        };
                    }
                    else
                    {
                        result.Success = false;
                        result.StatusCode = 0;
                        result.Message = spResult.Message;
                        result.Data = new { };
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "checklogindetails", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.StatusCode = 0;
                result.Data = new { };
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "checklogindetails", ex.Message));
                return Ok(result);
            }

        }
        [HttpPost]
        [Route("GetMemberResvationList")]
        public async Task<ActionResult<ApiResult>> GetMemberResvationList(SearchMemberUserVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };
                var spResult = await MemberRepository.GetMemberResvationList(input);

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
                        result.Data = new { };
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberResvationList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberResvationList", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #region Member Detail
        [HttpPost]
        [Route("MemberUpdateProfile")]
        public async Task<ActionResult<ApiResult>> MemberUpdateProfile(MobileUpdateProfile model)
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

                model.DisplayName = model.FirstName  +  model.LastName;
                var spResult = await MemberRepository.MemberUpdateProfile(model);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberUpdateProfile", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberUpdateProfile", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion
        [HttpPost]
        [Route("GetMemberDetail")]
        public async Task<ActionResult<ApiResult>> GetMemberDetail(String MemberID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };
                var spResult = await MemberRepository.GetMemberUserList(MemberID);



                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        var meberdetail = spResult.Data[0];
                        result.Data = new
                        {
                            meber = meberdetail
                        };

                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.Data = new { };
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberDetail", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberDetail", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }


        #region member Document
        [HttpPost]
        [Route("GetMemberDocumentByID")]
        public async Task<ActionResult<ApiResult>> GetMemberDocumentByID(string MemberID)
        {
            try
            {
                MemberDocumentModel input = new MemberDocumentModel();
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                //input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await MemberRepository.GetMemberDocumentModelByID(MemberID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {


                        result.Success = true;
                        var documentResult = spResult.Data == null ? new List<MemberDocumentModel>() : spResult.Data as List<MemberDocumentModel>;
                        foreach (var item in documentResult)
                        {
                            item.OriginalDocumentPath = _amazonS3Service.GetFileURLAsync(_documentUploadPathConfiguration.BaseBucket, item.CompanyID, string.Empty, "MEMBER", item.AssociattionID, item.FileName);
                            item.Thumbnail = _amazonS3Service.GetFileThumbURLAsync(_documentUploadPathConfiguration.BaseBucket, item.CompanyID, string.Empty, "MEMBER", item.AssociattionID, item.FileName);
                            item.MemberID = item.AssociattionID;
                        }
                        result.Data = documentResult as List<MemberDocumentModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberDocumentByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberDocumentByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpDelete]
        [Route("MemberDocumentDelete")]
        public async Task<ActionResult<ApiResult>> MemberDocumentDelete(MemberDocumentModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await DocumentRepository.DeleteDocumentByID(input.DocumentID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                        var deletedObject = await _amazonS3Service.FileDeleteAsync(_documentUploadPathConfiguration.BaseBucket, input.CompanyID, string.Empty, "MEMBER", input.MemberID, input.FileName);
                        var deletedThumbObject = await _amazonS3Service.FileThumbDeleteAsync(_documentUploadPathConfiguration.BaseBucket, input.CompanyID, string.Empty, "MEMBER", input.MemberID, input.FileName);

                        result.Success = true;
                        result.Data = spResult.Data;


                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberDocumentDelete", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberDocumentDelete", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("MemberUpsertDocument")]
        public async Task<ActionResult<ApiResult>> MemberUpsertDocument([FromForm] MobileDocument model)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                MemberDocumentModel input = new MemberDocumentModel();
                var item = input;
                // foreach (var item in input)
                // {
                string folderName = string.Empty;
                DocumentModel uplaodDoc = new DocumentModel();

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                uplaodDoc.CompanyID = model.CompanyID;
                if (string.IsNullOrEmpty(uplaodDoc.CompanyID))
                {
                    uplaodDoc.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                //uplaodDoc.UploadedBy = item.AssociattionID;
                uplaodDoc.AssociattionID = model.AssociattionID;
                uplaodDoc.AssociationType_Term = "MEMBER";
                uplaodDoc.DocumentTitle = model.DocumentTitle;
                uplaodDoc.DocumentNo = item.DocumentNo;
                uplaodDoc.IsActive = true;
                uplaodDoc.Status_Term = "ACTIVE";

                if (model.DocumentFile != null)
                {
                    FileInfo fileinfo = new FileInfo(model.DocumentFile.FileName);
                    uplaodDoc.Thumbnail = fileinfo.Extension;  //default set extension

                    folderName = AmazonS3Service.GetDocumentFullPath(_documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", model.AssociattionID) + @"/Document/";
                    uplaodDoc.FileName = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(model.DocumentFile.ContentDisposition).FileName.Trim('"'));

                    uplaodDoc.DocumentPath = Path.Combine(folderName, uplaodDoc.FileName);
                    uplaodDoc.DocumentType_Term = fileinfo.Extension;
                }

                var spResult = await DocumentRepository.InsertDocument(uplaodDoc);

                if (spResult != null)
                {
                    string documentID;

                    if (spResult.Success)
                    {
                        documentID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(uplaodDoc.CompanyID))
                        {
                            item.DocumentID = documentID;

                            #region Save File

                            if (model.DocumentFile != null)
                            {
                                var uploadDocumentObject = await _amazonS3Service.FileUploadAsync(model.DocumentFile, _documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", model.AssociattionID, uplaodDoc.FileName);
                                var uploadThumbnailDocumentObject = await _amazonS3Service.FileThumbnailUploadAsync(model.DocumentFile, _documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", item.AssociattionID, uplaodDoc.FileName);
                            }

                            #endregion Save Logo Image

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberInsertDocument", result.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberInsertDocument", ex.Message));
            }
            return Ok(result);
        }
        #endregion

        private string GenerateJSONWebToken(LoginResultVM loginResult)
        {
            return GenerateJSONWebToken(loginResult.UserID, loginResult.CompanyID, loginResult.DefaultPropertyID, loginResult.UserName, loginResult.EMail, loginResult.ExpiresIn, loginResult.Roles);
        }

        private string GenerateJSONWebToken(string memberID, string companyID, string propertyID, string userName, string email, long expiresIn, string roles)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(Constants.EncryptionKey);
            propertyID = (string.IsNullOrEmpty(propertyID) ? "" : propertyID);
            roles = (string.IsNullOrEmpty(roles) ? "" : roles); // "12e1b204-ba09-11eb-9273-1866da8a03e9,5f329723-c414-11eb-8b21-1866da8a03e9";

            IdentityModelEventSource.ShowPII = true;

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                   {
                        new Claim(ClaimTypes.Name, Convert.ToString(userName)),
                        new Claim(ClaimTypes.Email, Convert.ToString(email)),
                        new Claim("UserID", Convert.ToString(memberID)),
                        new Claim("CompanyID", Convert.ToString(companyID)),
                        new Claim("PropertyID", propertyID),
                   }),
                Expires = Utilities.GetCurrentDateTime().AddSeconds(expiresIn),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                NotBefore = Utilities.GetCurrentDateTime()
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        #region Transaction History
        [HttpPost]
        [Route("GetTransactionUnbilledList")]
        public async Task<ActionResult<ApiResult>> GetTransactionUnbilledList(MobileUnbille model)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };
                SearchFolioAllTransactioVM input = new SearchFolioAllTransactioVM();
                input.CompanyID = model.CompanyID;
                input.PropertyID = model.PropertyID;
                input.ReservationID = model.ReservationID;

                var spResult = await FolioRepository.GetUnbilledTransactionListForFolio(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<ViewFolioViewModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.Data = new { };
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionUnbilledList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionUnbilledList", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
        #region TransactionInvoice History

        [HttpPost]
        [Route("GetTransactionInvoice")]
        public async Task<ActionResult<ApiResult>> GetTransactionInvoice(MobileInvoice model)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
            try
            {
                SearchFolioInvoiceList input = new SearchFolioInvoiceList();
                input.CompanyID = model.CompanyID;
                input.ReservationID = model.ReservationID;
                // input.FolioID = model.FolioID;

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }


                var spResult = await FolioRepository.FolioInvoiceList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionInvoice", spResult.Message));
                    }
                }

                return Ok(result);

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionInvoice", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Member History
        [HttpPost]
        [Route("MemberHistoryList")]
        public async Task<ActionResult<ApiResult>> MemberHistoryList(SearchMemberHistory input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await MemberRepository.MemberHistoryList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<dynamic>() : spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberHistoryList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberHistoryList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region MobileNotice
        [HttpPost]
        [Route("MobileGetNoticeList")]
        public async Task<ActionResult<ApiResult>> GetNoticeList(Mobilenotice input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;


            SearchNoticeVM model = new SearchNoticeVM();
            model.CompanyID = input.CompanyID;
            model.PropertyID = input.PropertyID;
            model.ReservationID = input.ReservationID;
            model.PageNum = 1;
            model.PageSize = 100;
            model.Status_Term = "Open";
            model.NoticeType_Term = input.NoticeType_Term;

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ResMemberNoticeRepository.GetListBySearch(model);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = new
                        {
                            spResult.Data
                        };
                    }
                    else
                    {
                        result.Data = new { };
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
        [Route("MobileInsertNotice")]
        public async Task<ActionResult<ApiResult>> InsertNotice(MobilenoticeInsert model)
        {
            try
            {
                NoticeViewModel input = new NoticeViewModel();
                input.Notice.CompanyID = model.CompanyID;
                input.Notice.PropertyID = model.PropertyID;
                input.Notice.MemberID = model.MemberID;
                input.Notice.ReservationID = model.ReservationID;
                input.Notice.DateOfIssue = model.DateOfIssue;
                input.Notice.ActionDate = model.ActionDate;
                input.Notice.NoticeType_Term = model.NoticeType_Term;
                input.Notice.Note = model.Note;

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

        #region MobileInsertNotice
        [HttpPost]
        [Route("MobileinvoiceDetail")]
        public async Task<ActionResult<ApiResult>> FolioMonthlyConsolidateInvoice(SearchFolioInvoiceList model)
        {
            try
            {

                //input.Notice.Note = model.Note;

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var spResult = await FolioRepository.FolioMonthlyConsolidateInvoice(model);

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
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FolioMonthlyConsolidateInvoice", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FolioMonthlyConsolidateInvoice", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }

        }
        #endregion


        #region Mobile complaints
        [HttpPost]
        [Route("MobileComplaintsListAdd")]
        public async Task<ActionResult<ApiResult>> MobileComplaintsListAdd([FromForm] MobileComplaintsList model)
        {
            try
            {
                TicketModel input = new TicketModel();

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };
                input.TicketTitle = model.TicketTitle;
                    input.Location_Term = model.IssueRelatedType_Term;
                    input.IssueRelatedType_Term = model.IssueRelatedType_Term;
                    input.TicketCategory_Term = "Complain";
                    input.TicketBy_Term = "Member";
                    input.TicketStatus_Term = "Open";
                    input.CompanyID = model.CompanyID;
                    input.PropertyID = model.PropertyID;
                    input.TicketNote = model.TicketNote;
                    input.Priority_Term = model.Priority_Term;

                // input.FileName = model.FileName;
                // input.Imagepath = model.;

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                    if (string.IsNullOrEmpty(model.PropertyID))
                    {
                        model.PropertyID = clsCommon.GetPropertyId(userIdentity);
                    }

                    if (string.IsNullOrEmpty(model.CompanyID))
                    {
                        model.CompanyID = clsCommon.GetCompanyId(userIdentity);
                    }
                    var spResult = await TicketRepository.InsertTicket(input);

                    if (spResult != null)
                    {
                    string ticketID;
                   
                    if (spResult.Success)
                        {
                        ticketID = Convert.ToString(spResult.Data);
                        input.TicketID = ticketID;

                        for (int i = 0; i < model.ComplainFiles.Count; i++)
                        {
                            string folderName = string.Empty;
                            DocumentModel uplaodDoc = new DocumentModel();

                            uplaodDoc.AssociattionID = input.TicketID;
                            uplaodDoc.CompanyID = model.CompanyID;
                            uplaodDoc.AssociationType_Term = "MEMBER";
                            uplaodDoc.IsActive = true;
                            uplaodDoc.Status_Term = "ACTIVE";

                            if (model.ComplainFiles[i] != null)
                            {
                                FileInfo fileinfo = new FileInfo(model.ComplainFiles[i].FileName);
                                uplaodDoc.Thumbnail = fileinfo.Extension;  //default set extension

                                folderName = AmazonS3Service.GetDocumentFullPath(_documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, uplaodDoc.AssociationType_Term, uplaodDoc.AssociattionID) + @"/Document/";
                                uplaodDoc.FileName = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(model.ComplainFiles[i].ContentDisposition).FileName.Trim('"'));

                                uplaodDoc.DocumentPath = Path.Combine(folderName, uplaodDoc.FileName);
                                uplaodDoc.DocumentType_Term = fileinfo.Extension;
                            }
                            #region Save File

                            if (model.ComplainFiles[i] != null)
                            {
                                // update time add new document
                                if (!string.IsNullOrEmpty(model.ComplainFiles[i].FileName) && model.ComplainFiles[i] != null)
                                {
                                    var deletedObject = await _amazonS3Service.FileDeleteAsync(_documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", uplaodDoc.AssociattionID, uplaodDoc.FileName);
                                }
                            }
                            var spResult1 = await DocumentRepository.InsertDocument(uplaodDoc);

                            if (spResult1 != null)
                            {
                                string documentID;

                                if (spResult1.Success)
                                {
                                    documentID = Convert.ToString(spResult1.Data);
                                    if (!string.IsNullOrEmpty(uplaodDoc.CompanyID))
                                    {
                                        uplaodDoc.DocumentID = documentID;

                                        #region Save File

                                        if (model.ComplainFiles[i] != null)
                                        {
                                            var uploadDocumentObject = await _amazonS3Service.FileUploadAsync(model.ComplainFiles[i], _documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, uplaodDoc.PropertyID, uplaodDoc.AssociationType_Term, uplaodDoc.AssociattionID, uplaodDoc.FileName);
                                        }
                                        #endregion Save Logo Image

                                        result.Success = true;
                                        result.Data = spResult.Data;
                                    }
                                }
                            }
                            #endregion Save Logo Image
                        }

                        result.Success = true;
                            result.Data = spResult.Data;
                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            result.StatusValueCode = spResult.StatusValueCode;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MobileComplaintsListAdd", spResult.Message));
                        }
                    }
                    return Ok(result);
                }
            //}
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MobileComplaintsListAdd", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }

        }
        #endregion


        #region Mobile complaints List 
      
        [HttpPost]
        [Route("GetMobilecomplaintsList")]

        public async Task<ActionResult<ApiResult>> GetMobilecomplaintsList(SearchTicketVM input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };
                var spResult = await TicketRepository.GetHKPTicketList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMobilecomplaintsList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMobilecomplaintsList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}