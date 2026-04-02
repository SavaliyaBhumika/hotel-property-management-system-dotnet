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
    [Route("api/v1/Housekeeping")]
    [ApiController]
    public class HousekeepingController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public HousekeepingController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region hkpsections List 

        [HttpPost]
        [Route("GetHousekeepingList")]
        [RoleCheck(MenuName = Constants.MenuName.Housekeeper, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetHousekeepingList(SearchHousekeepingVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await housekeepingRepository.GetHousekeepingList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHousekeepingList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDepositList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion




        #region ReservationHouseKeeping

        [HttpPost]
        [Route("GetReservationHouseKeepingList")]
        [RoleCheck(MenuName = Constants.MenuName.Housekeeper, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetReservationHouseKeepingList(SearcReshHousekeepingVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await housekeepingRepository.GetReservationHouseKeepingList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationHouseKeepingList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDepositList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region UpdateReservationHouseKeeping

        [HttpPost]
        [Route("UpdateReservationHouseKeeping")]
        
        public async Task<ActionResult<ApiResult>> UpdateReservationHouseKeeping(ManageHousekeeping inputModel)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                var spResult = await housekeepingRepository.UpdateReservationHouseKeeping(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.HKPReservationID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "Updatehkpsections", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "Updatehkpsections", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion 



    }
}