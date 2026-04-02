using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;
using APIs.Services;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Member")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;

        public MemberController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, IAmazonS3Service amazonS3Service, IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration)
        {

            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _amazonS3Service = amazonS3Service;
            _documentUploadPathConfiguration = documentUploadPathConfiguration.Value;
        }

        [HttpPost]
        [Route("GetMemberList")]
        [RoleCheck(MenuName = Constants.MenuName.MemberList, ModuleName_Term = Constants.ModuleName.Frontdesk, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetMemberList()
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            SearchMemberVM input = new SearchMemberVM();
            input.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            input.PageNum = (int.Parse(Request.Form["start"].FirstOrDefault()) / input.PageSize + 1);
            input.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            input.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);

            if (string.IsNullOrEmpty(input.SearchText))
            {
                input.SearchText = Request.Form["search[value]"].FirstOrDefault();
            }
            var draw = Request.Form["draw"].FirstOrDefault();

            if (Request.Form["MemberID"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["MemberID"].FirstOrDefault()))
                {
                    input.MemberID = Request.Form["MemberID"].FirstOrDefault();
                }
            }

            if (Request.Form["MemberType_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["MemberType_Term"].FirstOrDefault()))
                {
                    input.MemberType_Term = Request.Form["MemberType_Term"].FirstOrDefault();
                }
            }

            if (Request.Form["Nationality_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["Nationality_Term"].FirstOrDefault()))
                {
                    input.Nationality_Term = Request.Form["Nationality_Term"].FirstOrDefault();
                }
            }

            if (Request.Form["Gender_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["Gender_Term"].FirstOrDefault()))
                {
                    input.Gender_Term = Request.Form["Gender_Term"].FirstOrDefault();
                }
            }

            if (Request.Form["Status_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["Status_Term"].FirstOrDefault()))
                {
                    input.Status_Term = Request.Form["Status_Term"].FirstOrDefault();
                }
            }

            if (Request.Form["MobileNo"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["MobileNo"].FirstOrDefault()))
                {
                    input.MobileNo = Request.Form["MobileNo"].FirstOrDefault();
                }
            }

            if (Request.Form["MobileNo2"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["MobileNo2"].FirstOrDefault()))
                {
                    input.MobileNo2 = Request.Form["MobileNo2"].FirstOrDefault();
                }
            }

            if (Request.Form["EMail"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["EMail"].FirstOrDefault()))
                {
                    input.EMail = Request.Form["EMail"].FirstOrDefault();
                }
            }

            if (Request.Form["SearchText"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["SearchText"].FirstOrDefault()))
                {
                    input.SearchText = Request.Form["SearchText"].FirstOrDefault();
                }
            }

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await MemberRepository.GetList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        RoleCheckModel roleCheck = RoleRightsRepository.GetRoleDataByMenuNameAndRoleID(Constants.ModuleName.Frontdesk, Constants.MenuName.MemberList, clsCommon.GetRoleIds(userIdentity), clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));

                        result.Success = true;
                       result.Data = new { List = spResult.Data, ExportRole = roleCheck.IsExport };
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberList", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetMemberFullDetailsByID")]
        public async Task<ActionResult<ApiResult>> GetMemberFullDetailsByID(SearchMemberVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await MemberRepository.GetMemberFullDetailsByID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberFullDetailsByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberFullDetailsByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetMemberDetailsByID")]
        public async Task<ActionResult<ApiResult>> GetMemberDetailsByID(SearchMemberVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await MemberRepository.GetMemberDetailsByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        var itemResult = spResult.Data == null ? new MemberViewModel() : spResult.Data as MemberViewModel;

                        if (!string.IsNullOrWhiteSpace(itemResult.member.Thumbnail))
                        {
                            itemResult.member.OldFileName = itemResult.member.Thumbnail;
                            itemResult.member.Thumbnail = _amazonS3Service.GetDocumentThumbURLAsync(_documentUploadPathConfiguration.BaseBucket, itemResult.member.CompanyID, string.Empty, "MEMBER", itemResult.member.MemberID, itemResult.member.Thumbnail);
                        }
                        result.Data = itemResult;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberDetailsByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMemberDetailsByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetByID")]
        public async Task<ActionResult<ApiResult>> GetByID(SearchMemberVM input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await MemberRepository.GetByID(input.MemberID);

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

        [HttpPost]
        [Route("MemberAddEdit")]
        [RoleCheck(MenuName = Constants.MenuName.MemberList, ModuleName_Term = Constants.ModuleName.Frontdesk, ActionType = Constants.ActionType.CreateUpdate)]
        public async Task<ActionResult<ApiResult>> MemberAddEdit([FromForm] MemberViewModel input, IFormFile ProfileImageFile)
        {
            var result = new ApiResult { };

            if (!string.IsNullOrEmpty(input.member.MemberID))
            {
                result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };
            }
            else
            {
                result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };
            }

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.member.CompanyID = clsCommon.GetCompanyId(userIdentity);
                var spResult = new ApiResult { };

                string oldPropertyProfilePic = input.member.OldFileName;
                string oldProfilePic = string.Empty;

                if (ProfileImageFile != null)
                {
                    input.member.Thumbnail = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(ProfileImageFile.ContentDisposition).FileName.Trim('"'));
                }

                if (!string.IsNullOrEmpty(input.member.OldFileName) && string.IsNullOrEmpty(input.member.Thumbnail))
                {
                    input.member.Thumbnail = input.member.OldFileName;
                }



                if (!string.IsNullOrEmpty(input.member.MemberID))
                {
                    var spReservation = await MemberRepository.GetByID(input.member.MemberID);

                    if (spReservation != null)
                    {
                        if (spReservation.Success)
                        {

                            if (spReservation.Data != null)
                            {
                                MemberModel member = spReservation.Data as MemberModel;

                                if (string.IsNullOrEmpty(input.member.OldFileName) && string.IsNullOrEmpty(input.member.Thumbnail))
                                {
                                    oldProfilePic = member.Thumbnail;
                                }

                                if (member != null && !string.IsNullOrEmpty(member.MemberID))
                                {
                                    member.BlockNote = input.member.BlockNote;
                                    member.BloodGroup_Term = input.member.BloodGroup_Term;
                                    member.DOB = input.member.DOB;
                                    member.EMail = input.member.EMail;
                                    member.FirstName = input.member.FirstName;
                                    member.FN_Country = input.member.FN_Country;
                                    member.FN_DateOfExpiry = input.member.FN_DateOfExpiry;
                                    member.FN_DateOfIssue = input.member.FN_DateOfIssue;
                                    member.FN_IsForeignNational = input.member.FN_IsForeignNational;
                                    member.FN_PassportNo = input.member.FN_PassportNo;
                                    member.FN_PlaceOfIssue = input.member.FN_PlaceOfIssue;
                                    member.FN_VISADateOfExpiry = input.member.FN_VISADateOfExpiry;
                                    member.FN_VISADateOfIssue = input.member.FN_VISADateOfIssue;
                                    member.FN_VISANo = input.member.FN_VISANo;
                                    member.FN_VISAPlaceOfIssue = input.member.FN_VISAPlaceOfIssue;
                                    member.Gender_Term = input.member.Gender_Term;
                                    member.LastName = input.member.LastName;
                                    member.MealPreference_Term = input.member.MealPreference_Term;
                                    member.MemberType_Term = input.member.MemberType_Term;
                                    member.MobileNo = input.member.MobileNo;
                                    member.Nationality_Term = input.member.Nationality_Term;
                                    member.Occupation_Term = input.member.Occupation_Term;
                                    member.Status_Term = input.member.Status_Term;
                                    member.Thumbnail = input.member.Thumbnail;
                                    member.Title = input.member.Title;
                                    member.CompanyName = input.member.CompanyName;
                                    member.LocalContactName = input.member.LocalContactName;
                                    member.LocalContactNo = input.member.LocalContactNo;
                                    input.member = member;
                                }
                            }
                        }
                    }
                }

                spResult = await MemberRepository.InsertUpdate(input, clsCommon.GetCompanyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));

                if (spResult != null)
                {
                    string memberID;

                    if (spResult.Success)
                    {
                        memberID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(memberID))
                        {
                            input.member.MemberID = memberID;

                            #region Save Logo Image

                            if (ProfileImageFile != null)
                            {
                                var response = _amazonS3Service.UploadDocumentAsync(ProfileImageFile, _documentUploadPathConfiguration.BaseBucket, input.member.CompanyID, string.Empty, "MEMBER", memberID, input.member.Thumbnail);
                                var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(ProfileImageFile, _documentUploadPathConfiguration.BaseBucket, input.member.CompanyID, string.Empty, "MEMBER", memberID, input.member.Thumbnail);

                            }
                            #endregion Save Logo Image

                            #region Delete Property Old THumbnail Picture

                            if (!string.IsNullOrEmpty(oldPropertyProfilePic) && ProfileImageFile != null)
                            {
                                var deleteItemProfile = await _amazonS3Service.DeleteUploadDocumentAsync(_documentUploadPathConfiguration.BaseBucket, input.member.CompanyID, string.Empty, "MEMBER", input.member.MemberID, oldPropertyProfilePic, true);
                            }
                            else if (string.IsNullOrEmpty(oldPropertyProfilePic) && ProfileImageFile == null)
                            {
                                var deleteItemProfile = await _amazonS3Service.DeleteUploadDocumentAsync(_documentUploadPathConfiguration.BaseBucket, input.member.CompanyID, string.Empty, "MEMBER", input.member.MemberID, oldProfilePic, true);
                            }

                            #endregion old image delete and new add image 
                        }
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberAddEdit", result.Message));

                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "MemberAddEdit", ex.Message));
                return Ok(result);
            }
        }

        #region Like DisLikes

        [HttpPost]
        [Route("LikeDislikeList")]
        public async Task<ActionResult<ApiResult>> LikeDislikeList(SearchLikesDislikesVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await MemberRepository.LikeDislikeList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "LikeDislikeList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "LikeDislikeList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("InsertLikeDislike")]
        public async Task<ActionResult<ApiResult>> InsertLikeDislike([FromForm] LikesDislikesModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await MemberRepository.InsertLikeDisLike(input);

                if (spResult != null)
                {
                    string likeDisLikeID;

                    if (spResult.Success)
                    {
                        likeDisLikeID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(likeDisLikeID))
                        {
                            input.LikeDislikeID = likeDisLikeID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertLikeDislike", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertLikeDislike", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpGet]
        [Route("LikeDislikeDelete")]
        public async Task<ActionResult<ApiResult>> LikeDislikeDelete(String likeDislikeId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await MemberRepository.LikeDislikeDelete(likeDislikeId, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "LikeDislikeDelete", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "LikeDislikeDelete", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region member Document
        [HttpPost]
        [Route("GetMemberDocumentByID")]
        public async Task<ActionResult<ApiResult>> GetMemberDocumentByID(MemberDocumentModel input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await MemberRepository.GetMemberDocumentModelByID(input.MemberID);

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
        public async Task<ActionResult<ApiResult>> MemberUpsertDocument([FromForm] List<MemberDocumentModel> input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                foreach (var item in input)
                {
                    string folderName = string.Empty;
                    DocumentModel uplaodDoc = new DocumentModel();

                    var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                    uplaodDoc.CompanyID = item.CompanyID;
                    if (string.IsNullOrEmpty(uplaodDoc.CompanyID))
                    {
                        uplaodDoc.CompanyID = clsCommon.GetCompanyId(userIdentity);
                    }
                    uplaodDoc.UploadedBy = clsCommon.GetLogInUserId(userIdentity);


                    uplaodDoc.AssociattionID = item.AssociattionID;
                    uplaodDoc.AssociationType_Term = "MEMBER";
                    uplaodDoc.DocumentTitle = item.DocumentTitle;
                    uplaodDoc.DocumentNo = item.DocumentNo;
                    uplaodDoc.DocumentID = item.DocumentID;
                    uplaodDoc.UpdateLog = item.UpdateLog;
                    uplaodDoc.IsActive = true;
                    uplaodDoc.Status_Term = "ACTIVE";

                    if (item.DocumentFileObj.DocumentFile != null)
                    {
                        FileInfo fileinfo = new FileInfo(item.DocumentFileObj.DocumentFile.FileName);
                        uplaodDoc.Thumbnail = fileinfo.Extension;  //default set extension

                        folderName = AmazonS3Service.GetDocumentFullPath(_documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", item.AssociattionID) + @"/Document/";
                        uplaodDoc.FileName = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(item.DocumentFileObj.DocumentFile.ContentDisposition).FileName.Trim('"'));

                        uplaodDoc.DocumentPath = Path.Combine(folderName, uplaodDoc.FileName);
                        uplaodDoc.DocumentType_Term = fileinfo.Extension;
                    }

                    // insert new and updated document
                    if (item.DocumentFileObj.DocumentFile != null)
                    {
                        // update time add new document
                        if (!string.IsNullOrEmpty(item.FileName) && item.DocumentFileObj.DocumentFile != null)
                        {
                            var deletedObject = await _amazonS3Service.FileDeleteAsync(_documentUploadPathConfiguration.BaseBucket, item.CompanyID, string.Empty, "MEMBER", item.AssociattionID, item.FileName);
                        }

                        if (string.IsNullOrEmpty(uplaodDoc.DocumentID))
                        {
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

                                        if (item.DocumentFileObj.DocumentFile != null)
                                        {
                                            var uploadDocumentObject = await _amazonS3Service.FileUploadAsync(item.DocumentFileObj.DocumentFile, _documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", item.AssociattionID, uplaodDoc.FileName);
                                            var uploadThumbnailDocumentObject = await _amazonS3Service.FileThumbnailUploadAsync(item.DocumentFileObj.DocumentFile, _documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", item.AssociattionID, uplaodDoc.FileName);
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
                        else
                        {
                            var spResult = await DocumentRepository.UpdateDocument(uplaodDoc);

                            if (spResult != null)
                            {

                                if (spResult.Success)
                                {
                                    if (!string.IsNullOrEmpty(uplaodDoc.CompanyID))
                                    {
                                        #region Save File

                                        if (item.DocumentFileObj.DocumentFile != null)
                                        {
                                            var uploadDocumentObject = await _amazonS3Service.FileUploadAsync(item.DocumentFileObj.DocumentFile, _documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", item.AssociattionID, uplaodDoc.FileName);
                                            var uploadThumbnailDocumentObject = await _amazonS3Service.FileThumbnailUploadAsync(item.DocumentFileObj.DocumentFile, _documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", item.AssociattionID, uplaodDoc.FileName);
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

                    }
                    else if (item.DocumentFileObj.DocumentFile == null && item.isDelete == true)
                    {
                        var spResult = await DocumentRepository.DeleteDocumentByID(item.DocumentID);

                        if (spResult != null)
                        {
                            if (spResult.Success)
                            {
                                var deletedObject = await _amazonS3Service.FileDeleteAsync(_documentUploadPathConfiguration.BaseBucket, item.CompanyID, string.Empty, "MEMBER", item.AssociattionID, item.FileName);
                                var deletedThumbObject = await _amazonS3Service.FileThumbDeleteAsync(_documentUploadPathConfiguration.BaseBucket, item.CompanyID, string.Empty, "MEMBER", item.AssociattionID, item.FileName);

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
                    }
                    else
                    {
                        uplaodDoc.DocumentPath = item.DocumentPath;
                        uplaodDoc.FileName = item.FileName;
                        uplaodDoc.DocumentType_Term = item.DocumentType_Term;
                        uplaodDoc.IsActive = item.IsActive;

                        // update only data
                        var spResult = await DocumentRepository.UpdateDocument(uplaodDoc);
                        if (spResult.Success)
                        {
                            if (!string.IsNullOrEmpty(uplaodDoc.CompanyID))
                            {
                                #region Save File

                                if (item.DocumentFileObj.DocumentFile != null)
                                {
                                    var uploadDocumentObject = await _amazonS3Service.FileUploadAsync(item.DocumentFileObj.DocumentFile, _documentUploadPathConfiguration.BaseBucket, uplaodDoc.CompanyID, string.Empty, "MEMBER", item.AssociattionID, uplaodDoc.FileName);
                                }

                                #endregion Save Logo Image

                                result.Success = true;
                                result.Data = spResult.Data;
                            }
                        }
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

        #region Complain
        [HttpPost]
        [Route("InsertComplain")]
        public async Task<ActionResult<ApiResult>> InsertComplain([FromForm] ResMemberComplainModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await ResMemberComplainRepository.Insert(input);

                if (spResult != null)
                {
                    string complainID;

                    if (spResult.Success)
                    {
                        complainID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(complainID))
                        {
                            input.ComplainID = complainID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertComplain", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertComplain", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("ComplainList")]
        public async Task<ActionResult<ApiResult>> ComplainList(ResMemberComplainModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ResMemberComplainRepository.ComplainList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ComplainList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ComplainList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpGet]
        [Route("ComplainDelete")]
        public async Task<ActionResult<ApiResult>> ComplainDelete(String complainId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await ResMemberComplainRepository.Delete(complainId, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ComplainDelete", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ComplainDelete", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Comment
        [HttpPost]
        [Route("GetReservatioNoList")]
        public async Task<ActionResult<ApiResult>> GetReservatioNoList(ReservationMemberModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ReservationMemberRepository.GetReservatioNoList(input.MemberID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<ReservationMemberModel>() : spResult.Data as List<ReservationMemberModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservatioNoList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservatioNoList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetCommentByID")]
        public async Task<ActionResult<ApiResult>> GetCommentByID(ResMemberComment input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ReservationMemberRepository.GetCommentByID(input.MemberID);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCommentByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCommentByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("UpsertComment")]
        public async Task<ActionResult<ApiResult>> UpsertComment([FromForm] ReservationMemberCommentsModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                foreach (var item in input.memberComments.ReservationMemberComments)
                {
                    var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                    if (string.IsNullOrEmpty(input.CompanyID))
                    {
                        input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                    }
                    if (item.Comment_Term != null && item.Status_Term != null)
                    {
                        if (string.IsNullOrEmpty(item.ResMemberCommentID))
                        {
                            input.MemberID = input.MemberID;
                            input.ReservationID = input.ReservationID;
                            input.UpdateLog = item.UpdateLog;
                            input.CompanyID = input.CompanyID;
                            input.Status_Term = item.Status_Term;
                            input.Comment_Term = item.Comment_Term;
                            input.IsActive = true;

                            var spResult = await ReservationMemberCommentsRepository.Insert(input);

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
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertComment", result.Message));
                                }
                            }
                        }
                        else
                        {
                            input.MemberID = input.MemberID;
                            input.ReservationID = input.ReservationID;
                            input.UpdateLog = item.UpdateLog;
                            input.CompanyID = input.CompanyID;
                            input.Status_Term = item.Status_Term;
                            input.Comment_Term = item.Comment_Term;
                            input.IsActive = true;
                            input.ResMemberCommentID = item.ResMemberCommentID;

                            var spResult = await ReservationMemberCommentsRepository.Update(input);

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
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertComment", result.Message));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertComment", ex.Message));
            }
            return Ok(result);
        }
        #endregion

        #region Preferences

        [HttpPost]
        [Route("PreferencesList")]
        public async Task<ActionResult<ApiResult>> PreferencesList(ResMemberPreferencesModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ResMemberPreferencesRepository.PreferenceList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PreferencesList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PreferencesList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("InsertPreference")]
        public async Task<ActionResult<ApiResult>> InsertPreference([FromForm] ResMemberPreferencesModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await ResMemberPreferencesRepository.Insert(input);

                if (spResult != null)
                {
                    string preferenceID;

                    if (spResult.Success)
                    {
                        preferenceID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(preferenceID))
                        {
                            input.PreferenceID = preferenceID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertPreference", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertPreference", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpGet]
        [Route("PreferenceDelete")]
        public async Task<ActionResult<ApiResult>> PreferenceDelete(String preferenceID, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await ResMemberPreferencesRepository.Delete(preferenceID, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PreferenceDelete", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PreferenceDelete", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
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


        #region CheckIn Member
        [HttpPost]
        [Route("CheckInMemberList")]
        [RoleCheck(MenuName = Constants.MenuName.GRCForm, ModuleName_Term = Constants.ModuleName.Frontdesk, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> CheckInMemberList(SearchCheckInMemberVM input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await MemberRepository.CheckInMemberList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        RoleCheckModel roleCheck = RoleRightsRepository.GetRoleDataByMenuNameAndRoleID(Constants.ModuleName.Frontdesk, Constants.MenuName.GRCForm, clsCommon.GetRoleIds(userIdentity), clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));

                        result.Success = true;
                        result.Data = new { List = spResult.Data == null ? new List<dynamic>() : spResult.Data as List<dynamic>, ExportRole = roleCheck.IsExport };

                        //result.Success = true;
                        //result.Data = spResult.Data == null ? new List<dynamic>() : spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckInMemberList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckInMemberList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("PrintCheckInMember")]
        public async Task<ActionResult<ApiResult>> PrintCheckInMember(string resMemberId)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                var CompanyID = clsCommon.GetCompanyId(userIdentity);

                var spResult = await MemberRepository.PrintCheckInMember(resMemberId, CompanyID);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PrintCheckInMember", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PrintCheckInMember", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }


        [HttpPost]
        [Route("CheckMemberDublication")]
        public async Task<ActionResult<ApiResult>> CheckMemberDublication(string MobileNo, string EmailID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = true,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                if (string.IsNullOrEmpty(MobileNo))
                    MobileNo = "";

                if (string.IsNullOrEmpty(EmailID))
                    EmailID = "";

                if (!string.IsNullOrEmpty(MobileNo))
                {
                    var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                    string strChkDataDuplication = BaseDataProvider.CheckDataDuplication("MemberID", "res_member", null, "CompanyID", clsCommon.GetCompanyId(userIdentity), null, null, "MobileNo", MobileNo.Trim());

                    if (!string.IsNullOrEmpty(strChkDataDuplication))
                    {
                        result.Success = false;
                        result.Message = string.Format("{0} {1}", "Member", "Already Exists With This Details,So Search And Select Member");
                        result.StatusValueCode = 1;
                        return result;
                    }
                }


                if (!string.IsNullOrEmpty(EmailID))
                {
                    var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                    string strChkDataDuplication = BaseDataProvider.CheckDataDuplication("MemberID", "res_member", null, "CompanyID", clsCommon.GetCompanyId(userIdentity), null, null, "EMail", EmailID.Trim());

                    if (!string.IsNullOrEmpty(strChkDataDuplication))
                    {
                        result.Success = false;
                        result.Message = string.Format("{0} {1}", "Member", "Already Exists With This Details,So Search And Select Member");
                        result.StatusValueCode = 1;
                        return result;
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckMemberDublication", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region Block Room
        [HttpPost]
        [Route("GetBlockRoomList")]
        public async Task<ActionResult<ApiResult>> GetBlockRoomList()
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            SearchBlockRoomVM input = new SearchBlockRoomVM();
            input.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            input.PageNum = (int.Parse(Request.Form["start"].FirstOrDefault()) / input.PageSize + 1);
            input.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            input.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var draw = Request.Form["draw"].FirstOrDefault();

            if (Request.Form["StartDate"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["StartDate"].FirstOrDefault()))
                {
                    input.StartDate = Convert.ToDateTime(Request.Form["StartDate"].FirstOrDefault());
                }
            }
            if (Request.Form["EndDate"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["EndDate"].FirstOrDefault()))
                {
                    input.EndDate = Convert.ToDateTime(Request.Form["EndDate"].FirstOrDefault());
                }
            }

            input.RoomNo = Request.Form["RoomNo"].FirstOrDefault();
            input.RoomTypeID = Request.Form["RoomTypeID"].FirstOrDefault();


            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await MemberRepository.GetBlockRoomList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetBlockRoomList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetBlockRoomList", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("InsertBlockRoom")]
        public async Task<ActionResult<ApiResult>> InsertBlockRoom([FromForm] BlockRoomViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.BlockRoom.CompanyID))
                {
                    input.BlockRoom.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.BlockRoom.PropertyID))
                {
                    input.BlockRoom.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await MemberRepository.InsertBlockRoom(input);

                if (spResult != null)
                {
                    string blockRoomID;

                    if (spResult.Success)
                    {
                        blockRoomID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(blockRoomID))
                        {
                            input.BlockRoom.BlockRoomID = blockRoomID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertBlockRoom", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertBlockRoom", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("UpdateBlockRoom")]
        public async Task<ActionResult<ApiResult>> UpdateBlockRoom([FromForm] BlockRoomViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.BlockRoom.CompanyID))
                {
                    input.BlockRoom.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.BlockRoom.PropertyID))
                {
                    input.BlockRoom.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                input.BlockRoom.IsActive = true;
                var spResult = await MemberRepository.UpdateBlockRoom(input);

                if (spResult != null)
                {
                    string blockRoomID;

                    if (spResult.Success)
                    {
                        blockRoomID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(blockRoomID))
                        {
                            input.BlockRoom.BlockRoomID = blockRoomID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateBlockRoom", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateBlockRoom", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpGet]
        [Route("DeleteBlockRoom")]
        public async Task<ActionResult<ApiResult>> DeleteBlockRoom(String blockRoomID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await MemberRepository.DeleteBlockRoom(blockRoomID);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteBlockRoom", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteBlockRoom", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetBlockRoomDetailsByID")]
        public async Task<ActionResult<ApiResult>> GetBlockRoomDetailsByID(SearchBlockRoomVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await MemberRepository.GetBlockRoomDetailsByID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetBlockRoomDetailsByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetBlockRoomDetailsByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Notice List
        [HttpPost]
        [Route("GetNoticeList")]
        public async Task<ActionResult<ApiResult>> GetNoticeList()
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            SearchNoticeVM input = new SearchNoticeVM();

            input.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            input.PageNum = (int.Parse(Request.Form["start"].FirstOrDefault()) / input.PageSize + 1);
            input.SortColumn = string.IsNullOrEmpty(input.SortColumn) ? null : Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            input.SortDirection = string.IsNullOrEmpty(input.SortDirection) ? null : Request.Form["order[0][dir]"].FirstOrDefault();
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            if (Request.Form["NoticeType_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["NoticeType_Term"].FirstOrDefault()))
                {
                    input.NoticeType_Term = Request.Form["NoticeType_Term"].FirstOrDefault();
                }
            }

            if (Request.Form["Status_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["Status_Term"].FirstOrDefault()))
                {
                    input.Status_Term = Request.Form["Status_Term"].FirstOrDefault();
                }
            }

            if (Request.Form["DateOfIssue"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["DateOfIssue"].FirstOrDefault()))
                {
                    input.DateOfIssue = Convert.ToDateTime(Request.Form["DateOfIssue"].FirstOrDefault());
                }
            }

            if (Request.Form["ActionDate"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["ActionDate"].FirstOrDefault()))
                {
                    input.ActionDate = Convert.ToDateTime(Request.Form["ActionDate"].FirstOrDefault());
                }
            }

            input.ReservationNo = string.IsNullOrEmpty(Request.Form["ReservationNo"].FirstOrDefault()) ? null : Request.Form["ReservationNo"].FirstOrDefault();
            input.RoomNo = string.IsNullOrEmpty(Request.Form["RoomNo"].FirstOrDefault()) ? null : Request.Form["RoomNo"].FirstOrDefault();
            input.ReservationID = string.IsNullOrEmpty(Request.Form["ReservationID"].FirstOrDefault()) ? null : Request.Form["ReservationID"].FirstOrDefault();

            if (!string.IsNullOrEmpty(Request.Form["draw"]))
            {
                var draw = Request.Form["draw"].FirstOrDefault();


            }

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

        [HttpPost]
        [Route("GetReservationNoticeList")]
        public async Task<ActionResult<ApiResult>> GetReservationNoticeList(SearchNoticeVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                if (
                    !string.IsNullOrEmpty(input.ReservationID) &&
                    !string.IsNullOrEmpty(input.CompanyID) && !string.IsNullOrEmpty(input.NoticeType_Term))
                {
                    var spResult = await ResMemberNoticeRepository.GetReservationNoticeList(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            if (spResult.Data != null)
                            {
                                bool IsReservationNoticeDate = false;

                                if (spResult.Data != null)
                                {
                                    if (spResult.Data.Count != 0)
                                    {
                                        IsReservationNoticeDate = true;
                                    }

                                    if (IsReservationNoticeDate)
                                    {
                                        result.Success = true;
                                        result.Data = spResult.Data;
                                    }
                                }
                            }

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetNoticeList", spResult.Message));
                        }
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

        [HttpPost]
        [Route("InsertNotice")]
        public async Task<ActionResult<ApiResult>> InsertNotice([FromForm] NoticeViewModel input)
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

        [HttpPost]
        [Route("UpdateNotice")]
        public async Task<ActionResult<ApiResult>> UpdateNotice([FromForm] NoticeViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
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

                input.Notice.IsActive = true;
                var spResult = await ResMemberNoticeRepository.Update(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateNotice", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateNotice", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpGet]
        [Route("DeleteNotice")]
        public async Task<ActionResult<ApiResult>> DeleteNotice(String resMemberNoticeID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await ResMemberNoticeRepository.Delete(resMemberNoticeID);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteNotice", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteNotice", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetNoticeDetailsByID")]
        public async Task<ActionResult<ApiResult>> GetNoticeDetailsByID(SearchNoticeVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ResMemberNoticeRepository.GetNoticeDetailsByID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetNoticeDetailsByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetNoticeDetailsByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}