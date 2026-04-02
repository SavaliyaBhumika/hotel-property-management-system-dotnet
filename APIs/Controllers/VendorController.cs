using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Vendor")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public VendorController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {

            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        [HttpPost]
        [Route("GetPayableAcctByID")]
        public async Task<ActionResult<ApiResult>> GetPayableAcctByID(SearchAccountVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await VendorRepository.GetPayableAcctList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPayableAcctByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPayableAcctByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("InsertVendor")]
        //[RoleCheck(MenuName = Constants.MenuName.Vendor, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertVendor([FromForm] VendorViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.Vendor.CompanyID))
                {
                    input.Vendor.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await VendorRepository.InsertVendor(input, clsCommon.GetLogInUserId(userIdentity));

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertVendor", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertVendor", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("UpdateVendor")]
       // [RoleCheck(MenuName = Constants.MenuName.Vendor, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateVendor([FromForm] VendorViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.Vendor.CompanyID))
                {
                    input.Vendor.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await VendorRepository.UpdateVendor(input, clsCommon.GetLogInUserId(userIdentity));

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateVendor", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateVendor", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpGet]
        [Route("DeleteVendor")]
        public async Task<ActionResult<ApiResult>> DeleteVendor(String vendorID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await VendorRepository.DeleteVendor(vendorID);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteVendor", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteVendor", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetVendorsDetailsByID")]
        public async Task<ActionResult<ApiResult>> GetVendorsDetailsByID(SearchVendorsVM input)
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

                var spResult = await VendorRepository.GetVendorsDetailsByID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetVendorsDetailsByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetVendorsDetailsByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]        [Route("GetVendorsList")]        //[RoleCheck(MenuName = Constants.MenuName.Vendor, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.View)]        public async Task<ActionResult<ApiResult>> GetVendorsList()        {

            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

            SearchVendorsVM input = new SearchVendorsVM();
            input.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            input.PageNum = (int.Parse(Request.Form["start"].FirstOrDefault()) / input.PageSize + 1);
            input.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            input.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);

            var draw = Request.Form["draw"].FirstOrDefault();

            if (Request.Form["BusinessDomain_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["BusinessDomain_Term"].FirstOrDefault()))
                {
                    input.BusinessDomain_Term = Request.Form["BusinessDomain_Term"].FirstOrDefault();
                }
            }
            if (Request.Form["Status_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["Status_Term"].FirstOrDefault()))
                {
                    input.Status_Term = Request.Form["Status_Term"].FirstOrDefault();
                }
            }

            input.CompanyName = Request.Form["CompanyName"].FirstOrDefault();

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await VendorRepository.GetVendorsList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetVendorsList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetVendorsList", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

    }}