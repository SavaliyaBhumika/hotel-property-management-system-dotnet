using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIs.Controllers
{
    [Route("api/v1/ProjectTermCategory")]
    [ApiController]
    public class ProjectTermCategoryController : ControllerBase
    {
        private ILoggerManager _logger;
        public ProjectTermCategoryController(ILoggerManager logger)
        {
            _logger = logger;
        }
        #region ProjectTermCategory Get By ID

        [Authorize]
        [HttpGet]
        [Route("GetProjectTermCategoryById")]
        public async Task<ActionResult<ApiResult>> GetProjectTermCategoryById(String projectTermCategoryID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ProjectTermCategoryRepository.GetProjectTermCategoryById(projectTermCategoryID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new ProjectTermCategoryResultVM() : spResult.Data as ProjectTermCategoryResultVM;
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermCategoryById", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermCategoryById", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion
        #region ProjectTermCategory Get List

        [Authorize]
        [HttpPost]
        [Route("GetProjectTermCategoryList")]
        public async Task<ActionResult<ApiResult>> GetProjectTermCategoryList(SearchProjectTermCategoryVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ProjectTermCategoryRepository.GetProjectTermCategoryList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<ProjectTermCategoryResultVM>() : spResult.Data as List<ProjectTermCategoryResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermCategoryList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermCategoryList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion
    }
}