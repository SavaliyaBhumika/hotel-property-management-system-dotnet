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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Purchaserenots")]
    [ApiController]
    public class PurchaserenotsController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public PurchaserenotsController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region GetPurchaserenots List 
        [HttpPost]
        [Route("GetPurchaserenotsList")]
        public async Task<ActionResult<ApiResult>> GetPurchaserenotsList(SearchPurchaserenotsVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await PurchaserenotsRepository.GetPurchaserenotsList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<Purchaserequestnote>() : spResult.Data as List<Purchaserequestnote>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPurchaserenotsList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPurchaserenotsList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion



        #region InsertPurchaserenots Insert
        [HttpPost]
        [Route("InsertPurchaserenots")]
        public async Task<ActionResult<ApiResult>> InsertPurchaserenots([FromForm] PurchaserequestnoteViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.Purchasere.CreatedBy))
                {
                    input.Purchasere.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.Purchasere.CompanyID))
                {
                    input.Purchasere.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.Purchasere.PropertyID))
                {
                    input.Purchasere.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await PurchaserenotsRepository.InsertPurchaserenots(input);

                if (spResult != null)
                {
                    string PRNID;

                    if (spResult.Success)
                    {
                        PRNID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(PRNID))
                        {
                            input.Purchasere.PRNID = PRNID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }

                        foreach (var item in input.Purchaseredetail)
                        {
                            Purchaserequestnotedetail detail = new Purchaserequestnotedetail();

                            detail.CompanyID = input.Purchasere.CompanyID;
                            detail.PropertyID = input.Purchasere.PropertyID;
                            detail.PRNID = input.Purchasere.PRNID;
                            detail.ItemID = item.ItemID;
                            detail.ItemName = item.ItemName;
                            detail.RequestNote = item.RequestNote;
                            detail.Qty = item.Qty;
                            detail.UOM_Term = item.UOM_Term;

                            var spResult1 = await PurchaserenotsRepository.PurchaserequestnotedetailAdd(detail);
                        }

                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertPurchaserenots", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertPurchaserenots", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region UpdatePurchaserenots  Update

        [Authorize]
        [HttpPost]
        [Route("UpdatePurchaserenots")]
        public async Task<ActionResult<ApiResult>> UpdatePurchaserenots([FromForm] PurchaserequestnoteViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.Purchasere.CreatedBy))
                {
                    input.Purchasere.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.Purchasere.CompanyID))
                {
                    input.Purchasere.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.Purchasere.PropertyID))
                {
                    input.Purchasere.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await PurchaserenotsRepository.UpdatePurchaserenots(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        
                        if (!string.IsNullOrEmpty(input.Purchasere.PRNID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            var wfdresult = await PurchaserenotsRepository.DeletePurchaserequestnotedetail(input.Purchasere.PRNID);
                        }

                        foreach (var item in input.Purchaseredetail)
                        {
                            Purchaserequestnotedetail detail = new Purchaserequestnotedetail();

                            detail.CompanyID = input.Purchasere.CompanyID;
                            detail.PropertyID = input.Purchasere.PropertyID;
                            detail.PRNID = input.Purchasere.PRNID;
                            detail.ItemID = item.ItemID;
                            detail.ItemName = item.ItemName;
                            detail.RequestNote = item.RequestNote;
                            detail.Qty = item.Qty;
                            detail.UOM_Term = item.UOM_Term;

                            var spResult1 = await PurchaserenotsRepository.PurchaserequestnotedetailAdd(detail);
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdatePurchaserenots", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdatePurchaserenots", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region GetByPurchaserenots GetById
        [HttpPost]
        [Route("GetByPurchaserenotsGetById")]
        public async Task<ActionResult<ApiResult>> GetByPurchaserenotsGetById(SearchPurchaserenotsVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await PurchaserenotsRepository.GetByPurchaserenotsGetById(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByPurchaserenotsGetById", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByPurchaserenotsGetById", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region Purchasere Delete

        [Authorize]
        [HttpGet]
        [Route("DeletePurchaserenots")]
        public async Task<ActionResult<ApiResult>> DeletePurchaserenots(string Prnid)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };

            try
            {
                //var wfdresult = await AccountRepository.DeleteAccountTax(null, AccountId, updateLog);
                var spResult = await PurchaserenotsRepository.DeletePurchaserenots(Prnid);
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeletePurchaserenots", result.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeletePurchaserenots", result.Message));
                return Ok(result);
            }
        }

        #endregion

    }
}