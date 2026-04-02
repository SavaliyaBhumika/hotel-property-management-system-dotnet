using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Logger;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Wing")]
    [ApiController]
    public class WingController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public WingController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region Wing List 

        //[Authorize]
        [HttpPost]
        [Route("GetWingList")]
        [RoleCheck(MenuName = Constants.MenuName.FloorSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetWingList(SearchWingVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await WingRepository.GetWingList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<WingModel>() : spResult.Data as List<WingModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetWingList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetWingList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Wing Insert

        //[Authorize]
        [HttpPost]
        [Route("InsertWing")]
        [RoleCheck(MenuName = Constants.MenuName.FloorSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertWing([FromForm] WingViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CreatedBy))
                {
                    input.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                var floorlist = new List<FloorModel>();
                floorlist = input.floorList.Where(c => c.IsCheckedFloor == true).ToList();
                var spResult = await WingRepository.InsertWing(input);

                if (spResult != null)
                {
                    string WingID;

                    if (spResult.Success)
                    {
                        WingID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(WingID))
                        {
                            input.WingID = WingID;
                            for (var i = 0; i < floorlist.Count; i++)
                            {
                                var wingFloor = new WingFloorModel();
                                wingFloor.CompanyID = input.CompanyID;
                                wingFloor.PropertyID = input.PropertyID;
                                wingFloor.WingID = input.WingID;
                                wingFloor.FloorID = input.floorList[i].FloorID;

                                var wfresult = await WingFloorRepository.InsertWingFloor(wingFloor);

                                if (wfresult != null)
                                {
                                    if (wfresult.Success)
                                    {
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Data = wfresult.Message;
                                    }
                                }
                            }
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertWing", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertWing", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Wing Update

        //  [Authorize]
        [HttpPost]
        [Route("UpdateWing")]
        [RoleCheck(MenuName = Constants.MenuName.FloorSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateWing([FromForm] WingViewModel inputModel)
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

                if (string.IsNullOrEmpty(inputModel.UpdatedBy))
                {
                    inputModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var floorlist = new List<FloorModel>();
                floorlist = inputModel.floorList.Where(c => c.IsCheckedFloor == true).ToList();
                var spResult = await WingRepository.UpdateWing(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.WingID))
                        {
                            var searchWingFloor = new SearchWingFloorVM();
                            searchWingFloor.WingID = inputModel.WingID;

                            var wfdresult = await WingFloorRepository.DeleteWingFloor(searchWingFloor);

                            for (var i = 0; i < floorlist.Count; i++)
                            {
                                var wingFloor = new WingFloorModel();
                                wingFloor.CompanyID = inputModel.CompanyID;
                                wingFloor.PropertyID = inputModel.PropertyID;
                                wingFloor.WingID = inputModel.WingID;
                                wingFloor.FloorID = inputModel.floorList[i].FloorID;

                                var wfresult = await WingFloorRepository.InsertWingFloor(wingFloor);

                                if (wfresult != null)
                                {
                                    if (wfresult.Success)
                                    {
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Data = wfresult.Message;
                                    }
                                }
                            }
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateWing", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateWing", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Wing Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteWing")]
        [RoleCheck(MenuName = Constants.MenuName.FloorSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteWing(String WingId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };

                var searchWingFloor = new SearchWingFloorVM();
                searchWingFloor.WingID = WingId;

                var spResult = await WingRepository.DeleteWing(WingId, updateLog);

                var wfdresult = await WingFloorRepository.DeleteWingFloor(searchWingFloor);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteWing", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteWing", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Get Wing By Id 

        //[Authorize]
        [HttpPost]
        [Route("GetWingByID")]
        public async Task<ActionResult<ApiResult>> GetWingByID(SearchWingVM input)
        {
            try
            {
                var response = new WingViewModel();
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await WingRepository.GetWingByID(input);

                var wingFloorModel = new SearchWingFloorVM();
                wingFloorModel.CompanyID = input.CompanyID;
                wingFloorModel.PropertyID = input.PropertyID;
                wingFloorModel.WingID = input.WingID;
                wingFloorModel.PageNum = 1;
                wingFloorModel.PageSize = 100;

                var spResult1 = await WingFloorRepository.GetWingFloorList(wingFloorModel);
                response = spResult.Data as WingViewModel;
                response.wingFloorList = spResult1.Data as List<WingFloorModel>;

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = response;//spResult.Data == null ? new WingViewModel() : spResult.Data as WingViewModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetWingByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetWingByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
        #region Wing List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetWingListDDl")]
        public async Task<ActionResult<ApiResult>> GetWingListDDL(SearchWingVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await WingRepository.GetWingList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<WingModel>() : spResult.Data as List<WingModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetWingList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetWingList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion



        #region Wing List 

        
        [HttpPost]
        [Route("GetWingFloorList")]
        public async Task<ActionResult<ApiResult>> GetWingFloorList(SearchWingFloorVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await WingFloorRepository.GetWingFloorList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<WingFloorModel>() : spResult.Data as List<WingFloorModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetWingFloorList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetWingFloorList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

    }
}
