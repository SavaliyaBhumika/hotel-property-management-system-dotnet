using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIs.Controllers
{
    [Route("api/v1/Ticket")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public TicketController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region HKP Ticket Insert

        [Authorize]
        [HttpPost]
        [Route("InsertHKPTicket")]
        //[RoleCheck(MenuName = Constants.MenuName.SOPSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertHKPTicket([FromForm] TicketViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };
                input.ticketModel.Location_Term = input.ticketModel.IssueRelatedType_Term;
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.ticketModel.PropertyID))
                {
                    input.ticketModel.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.ticketModel.CompanyID))
                {
                    input.ticketModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }


                var spResult = await TicketRepository.InsertTicket(input.ticketModel);

                if (spResult != null)
                {
                    string ticketId;

                    if (spResult.Success)
                    {
                        ticketId = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(ticketId))
                        {
                            for (var i = 0; i < input.ticketDetailModel.Count; i++)
                            {
                                TicketDetailModel ticketDetail = new TicketDetailModel()
                                {
                                    TicketID = ticketId,
                                    CompanyID = input.ticketModel.CompanyID,
                                    PropertyID = input.ticketModel.PropertyID,
                                    AssignTo = input.ticketDetailModel[i].AssignTo,
                                    AssignType_Term = input.ticketDetailModel[i].AssignType_Term,
                                    StartDate = input.ticketDetailModel[i].StartDate,
                                    EndDate = input.ticketDetailModel[i].EndDate,
                                    ActualStartDate = input.ticketDetailModel[i].ActualStartDate,
                                    ActualEndDate = input.ticketDetailModel[i].ActualEndDate,
                                    AssignOn = input.ticketDetailModel[i].AssignOn,
                                    Remarks = input.ticketDetailModel[i].Remarks,
                                    AssignBy = input.ticketDetailModel[i].AssignBy,
                                    MiscExpenseBillID = input.ticketDetailModel[i].MiscExpenseBillID,
                                    Amt = input.ticketDetailModel[i].Amt
                                };

                                var detailResult = await TicketRepository.InsertTicketDetail(ticketDetail);
                            }

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertHKPTicket", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertHKPTicket", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region HKP Ticket List 

        [Authorize]
        [HttpPost]
        [Route("GetHKPTicketList")]
        //[RoleCheck(MenuName = Constants.MenuName.SOPSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetHKPTicketList(SearchTicketVM input)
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHKPTicketList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHKPTicketList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region HKP Ticket Get by ID 

        [Authorize]
        [HttpPost]
        [Route("GetHKPTicketByID")]
        //[RoleCheck(MenuName = Constants.MenuName.SOPSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetHKPTicketByID(SearchTicketVM input)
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
                TicketViewModel tiketModel = new TicketViewModel();
                var spResult = await TicketRepository.GetHKPTicketById(input);
                tiketModel.ticketModel = spResult.Data;

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        input.TicketID = tiketModel.ticketModel.TicketID;
                        var ticketDetailResult = await TicketRepository.GetHKPTicketDetailList(input);
                        if (ticketDetailResult != null && ticketDetailResult.Success)
                        {
                            tiketModel.ticketDetailModel = ticketDetailResult.Data;
                            result.Success = true;
                            result.Data = tiketModel;
                        }
                        else
                        {
                            result.Success = false;
                            result.Message = ticketDetailResult.Message;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHKPTicketByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHKPTicketByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region HKP Ticket Update

        [Authorize]
        [HttpPost]
        [Route("UpdateHKPTicket")]
        //[RoleCheck(MenuName = Constants.MenuName.SOPSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> UpdateHKPTicket([FromForm] TicketViewModel input)
        {

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                input.ticketModel.Location_Term = input.ticketModel.IssueRelatedType_Term;
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.ticketModel.PropertyID))
                {
                    input.ticketModel.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.ticketModel.CompanyID))
                {
                    input.ticketModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }


                var spResult = await TicketRepository.UpdateTicket(input.ticketModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        var deleteTicketDetail = await TicketRepository.DeleteTicketDetail(input.ticketModel.TicketID);

                        for (var i = 0; i < input.ticketDetailModel.Count; i++)
                        {
                            TicketDetailModel ticketDetail = new TicketDetailModel()
                            {
                                TicketID = input.ticketModel.TicketID,
                                CompanyID = input.ticketModel.CompanyID,
                                PropertyID = input.ticketModel.PropertyID,
                                AssignTo = input.ticketDetailModel[i].AssignTo,
                                AssignType_Term = input.ticketDetailModel[i].AssignType_Term,
                                StartDate = input.ticketDetailModel[i].StartDate,
                                EndDate = input.ticketDetailModel[i].EndDate,
                                ActualStartDate = input.ticketDetailModel[i].ActualStartDate,
                                ActualEndDate = input.ticketDetailModel[i].ActualEndDate,
                                AssignOn = input.ticketDetailModel[i].AssignOn,
                                Remarks = input.ticketDetailModel[i].Remarks,
                                AssignBy = input.ticketDetailModel[i].AssignBy,
                                MiscExpenseBillID = input.ticketDetailModel[i].MiscExpenseBillID,
                                Amt = input.ticketDetailModel[i].Amt
                            };

                            var detailResult = await TicketRepository.InsertTicketDetail(ticketDetail);
                        }

                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateHKPTicket", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateHKPTicket", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region HKP Ticket Status Update

        [Authorize]
        [HttpPost]
        [Route("UpdateTicketStatus")]
        //[RoleCheck(MenuName = Constants.MenuName.SOPSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> UpdateTicketStatus([FromForm]TicketViewModel input)
        {

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.ticketModel.PropertyID))
                {
                    input.ticketModel.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.ticketModel.CompanyID))
                {
                    input.ticketModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }


                var spResult = await TicketRepository.UpdateTicket(input.ticketModel);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateHKPTicket", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateHKPTicket", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion
    }
}