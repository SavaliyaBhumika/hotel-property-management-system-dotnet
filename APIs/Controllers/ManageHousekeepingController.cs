using System;
using System.Collections.Generic;
using System.Linq;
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
    [Route("api/v1/ManageHousekeeping")]
    [ApiController]
    public class ManageHousekeepingController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public ManageHousekeepingController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }


        #region hkpsections List 

        [HttpPost]
        [Route("GetManageHousekeepingList")]
        [RoleCheck(MenuName = Constants.MenuName.Schedule, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetManageHousekeepingList(SearchManageHousekeepingVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ManageHousekeepingRepository.GetManageHousekeepingList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetManageHousekeepingList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetManageHousekeepingList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region wid_hkp_Mark_as_Clean
        [HttpPost]
        [Route("hkpMarkasClean")]
        public async Task<ActionResult<ApiResult>> hkpMarkasClean(SearchhkpMarkasCleanVm input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await ManageHousekeepingRepository.hkpMarkasClean(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "hkpMarkasClean", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "hkpMarkasClean", result.Message));
                return Ok(result);
            }
        }
        #endregion


        #region Update select Housekeeper
        [HttpPost]
        [Route("UpdateselectHousekeeper")]
        public async Task<ActionResult<ApiResult>>UpdateselectHousekeeper([FromForm] HkpSelectHousekeeper input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await ManageHousekeepingRepository.UpdateselectHousekeeper(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Message = "HouseKeeper Name Updated";
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "hkpMarkasClean", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "hkpMarkasClean", result.Message));
                return Ok(result);
            }
        }
        #endregion
    }
}