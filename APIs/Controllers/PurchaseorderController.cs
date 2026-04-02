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
    [Route("api/v1/Purchaseorder")]
    [ApiController]
    public class PurchaseorderController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public PurchaseorderController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region GetPurchase order List 
        [HttpPost]
        [Route("GetPurchaseorderList")]
        public async Task<ActionResult<ApiResult>> GetPurchaseorderList(SearchPurchaseorderVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await PurchaseorderListRepository.GetPurchaseorderList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<Purchaseorder>() : spResult.Data as List<Purchaseorder>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPurchaseorderList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPurchaseorderList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion



        #region Insert Purchase order Insert
        [HttpPost]
        [Route("InsertPurchaseorder")]
        public async Task<ActionResult<ApiResult>> InsertPurchaseorder([FromForm] PurchaseorderViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.Pro.CreatedBy))
                {
                    input.Pro.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.Pro.CompanyID))
                {
                    input.Pro.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                

                var spResult = await PurchaseorderListRepository.InsertPurchaseorder(input);

                if (spResult != null)
                {
                    string PurchaseOrderID;

                    if (spResult.Success)
                    {
                        PurchaseOrderID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(PurchaseOrderID))
                        {
                            input.Pro.PurchaseOrderID = PurchaseOrderID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }

                        foreach (var item in input.Prodetail)
                        {
                            Purchaseorderdetail detail = new Purchaseorderdetail();

                            detail.CompanyID = input.Pro.CompanyID;
                            detail.PurchaseOrderID = input.Pro.PurchaseOrderID;
                            detail.ItemID = item.ItemID;
                            detail.Qty = item.Qty;
                            detail.Rate = item.Rate;
                            detail.TAX = item.TAX;
                            detail.ItemDetail = item.ItemDetail;
                            detail.Total = item.Total;

                            var spResult1 = await PurchaseorderListRepository.PurchaseorderdetailInsert(detail);
                        }

                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertPurchaseorder", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertPurchaseorder", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region UpdatePurchaserenots  Update

        [Authorize]
        [HttpPost]
        [Route("UpdatePurchaseorder")]
        public async Task<ActionResult<ApiResult>> UpdatePurchaseorder([FromForm] PurchaseorderViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.Pro.CreatedBy))
                {
                    input.Pro.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.Pro.CompanyID))
                {
                    input.Pro.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await PurchaseorderListRepository.UpdatePurchaseorder(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {

                        if (!string.IsNullOrEmpty(input.Pro.PurchaseOrderID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            var wfdresult = await PurchaseorderListRepository.Deletepurchaseorderdetail(input.Pro.PurchaseOrderID);
                        }

                        foreach (var item in input.Prodetail)
                        {
                            Purchaseorderdetail detail = new Purchaseorderdetail();

                            detail.CompanyID = input.Pro.CompanyID;
                            detail.PurchaseOrderID = input.Pro.PurchaseOrderID;
                            detail.ItemID = item.ItemID;
                            detail.Qty = item.Qty;
                            detail.Rate = item.Rate;
                            detail.TAX = item.TAX;
                            detail.ItemDetail = item.ItemDetail;
                            detail.Total = item.Total;

                            var spResult1 = await PurchaseorderListRepository.PurchaseorderdetailInsert(detail);
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdatePurchaseorder", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdatePurchaseorder", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

#endregion



        #region GetBy Purchase order GetById
        [HttpPost]
        [Route("GetByPurchaseorderGetById")]
        public async Task<ActionResult<ApiResult>> GetByPurchaseorderGetById(SearchPurchaseorderVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await PurchaseorderListRepository.GetByPurchaseorderGetById(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByPurchaseorderGetById", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByPurchaseorderGetById", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region DeletePurchaseorder Delete
        [Authorize]
        [HttpGet]
        [Route("DeletePurchaseorder")]
        public async Task<ActionResult<ApiResult>> DeletePurchaseorder(string purchaseOrderID)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };

            try
            {
                //var wfdresult = await AccountRepository.DeleteAccountTax(null, AccountId, updateLog);
                var spResult = await PurchaseorderListRepository.DeletePurchaseorder(purchaseOrderID);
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeletePurchaseorder", result.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeletePurchaseorder", result.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Getpurchaseorderdetail order List 
        [HttpPost]
        [Route("GetpurchaseorderdetailList")]
        public async Task<ActionResult<ApiResult>> GetpurchaseorderdetailList(SearchPurchaseorderVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await PurchaseorderListRepository.GetpurchaseorderdetailList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<Purchaseorderdetail>() : spResult.Data as List<Purchaseorderdetail>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPurchaseorderList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPurchaseorderList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region Insert InsertGoodsreceived Insert
        [HttpPost]
        [Route("InsertGoodsreceived")]
        public async Task<ActionResult<ApiResult>> InsertGoodsreceived([FromForm] GoodsreceivViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                if (string.IsNullOrEmpty(input.goodsreceiv.ReceivedBy))
                {
                    input.goodsreceiv.ReceivedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.goodsreceiv.CompanyID))
                {
                    input.goodsreceiv.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }


                var spResult = await PurchaseorderListRepository.InsertGoodsreceived(input);

                if (spResult != null)
                {
                    string ID;

                    if (spResult.Success)
                    {
                        ID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(ID))
                        {
                            input.goodsreceiv.ID = ID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }

                        foreach (var item in input.goodsreceivedetail)
                        {
                            Goodsreceivedetail detail = new Goodsreceivedetail();

                            detail.CompanyID = input.goodsreceiv.CompanyID;
                            detail.ID = input.goodsreceiv.ID;
                            detail.ItemID = item.ItemID;
                            detail.OrderedQty = item.OrderedQty;
                            detail.ReceivedQty = item.ReceivedQty;
                            detail.DueQty = item.OrderedQty - item.ReceivedQty;

                            var spResult1 = await PurchaseorderListRepository.InsertGoodsreceiveddetail(detail);
                        }

                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertGoodsreceived", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertGoodsreceived", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

    }
}