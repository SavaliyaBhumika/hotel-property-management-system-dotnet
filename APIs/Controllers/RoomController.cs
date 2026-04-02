using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Logger;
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
    [Route("api/v1/Room")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public RoomController(IHttpContextAccessor httpContextAccessor,ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }


        #region Room List 

        [Authorize]
        [HttpPost]
        [Route("GetRoomList")]
        [RoleCheck(MenuName = Constants.MenuName.RoomSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetRoomList(SearchRoomVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await RoomRepository.GetRoomList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<RoomsModel>() : spResult.Data as List<RoomsModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Room Insert

        [Authorize]
        [HttpPost]
        [Route("InsertRoom")]
        [RoleCheck(MenuName = Constants.MenuName.RoomSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertRoom([FromForm] RoomViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.RoomModel.CreatedBy))
                {
                    input.RoomModel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.RoomModel.CompanyID))
                {
                    input.RoomModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                string refRoomId = null;
                var spResult = new ApiResult();
                var roomType = new SearchRoomTypeModel();
                var noOfBeds = new RoomTypeViewModel();

                roomType.RoomTypeID = input.RoomModel.RoomTypeID;
                roomType.CompanyID = input.RoomModel.CompanyID;
                input.RoomModel.PropertyID = input.RoomModel.PropertyID;
                var spresult1 = await RoomTypesRepository.GetRoomTypeByID(roomType);
                noOfBeds = spresult1.Data;
                if (input.RoomModel.IsAddNewBed)
                {
                    bool isActivebed = true;
                    SearchRoomVM roomModal = new SearchRoomVM()
                    {
                        RoomTypeID = input.RoomModel.RoomTypeID,
                        RoomID = input.RoomModel.RoomID,
                        CompanyID = input.RoomModel.CompanyID,
                        PropertyID = input.RoomModel.PropertyID
                    };
                    var existRoom = await RoomRepository.GetAllRoomList(roomModal);
                    if (existRoom != null) {
                        if (existRoom.Success) {
                            var existingRoom = existRoom.Data;
                            for (var i=0;i < existingRoom.Count; i++) {
                                if (isActivebed) {
                                    isActivebed = false;
                                    SearchRoomVM roomInput = new SearchRoomVM()
                                    {
                                        RoomID = existingRoom[i].RoomID,
                                        CompanyID = existingRoom[i].CompanyID,
                                        PropertyID = existingRoom[i].PropertyID
                                    };
                                    var roomActive = await RoomRepository.SetBedActive(roomInput);
                                    if (roomActive != null)
                                    {
                                        if (roomActive.Success)
                                        {
                                            result.Success = true;
                                            result.Data = roomActive.Data;
                                        }
                                        else
                                        {
                                            result.Success = false;
                                            result.Message = roomActive.Message;
                                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateBedStatus", roomActive.Message));
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (isActivebed) {
                        input.RoomModel.RoomNo = input.RoomModel.RoomNo.Replace(Constants.GeneralDataList.RomanNumber[0], "");
                        input.RoomModel.RoomNo = $"{input.RoomModel.RoomNo}{Constants.GeneralDataList.RomanNumber[input.RoomModel.NoOfBeds]}";
                        input.RoomModel.RefRoomID = input.RoomModel.RoomID;
                        input.RoomModel.NoOfBeds = input.RoomModel.NoOfBeds + 1;
                        spResult = await RoomRepository.InsertRoom(input.RoomModel);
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
                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRoom", spResult.Message));
                            }
                        }
                    }
                }
                else
                {
                    input.RoomModel.NoOfBeds = noOfBeds.NoOfBeds;
                    var roomNo = input.RoomModel.RoomNo;
                    for (var i = 0; i < noOfBeds.NoOfBeds; i++)
                    {
                        bool isError = true;
                        input.RoomModel.RefRoomID = refRoomId;
                        input.RoomModel.RoomNo = $"{roomNo} - {Constants.GeneralDataList.RomanNumber[i]}";
                        spResult = await RoomRepository.InsertRoom(input.RoomModel);
                        if (i == 0)
                        {
                            refRoomId = Convert.ToString(spResult.Data);
                        }
                        if (!spResult.Success && isError) {
                            isError = false;
                            result.Success = false;
                            result.Message = spResult.Message;
                        }
                    }

                    var attributList = new List<AttributesModel>();
                    attributList = input.AttrbuteList.Where(c => c.IsAttributeChecked == true).ToList();

                    var featureList = new List<FeaturesModel>();
                    featureList = input.FeatureList.Where(c => c.IsFeatureChecked == true).ToList();


                    if (spResult != null)
                    {
                        string RoomID;

                        if (spResult.Success)
                        {
                            RoomID = refRoomId;

                            if (!string.IsNullOrEmpty(RoomID))
                            {
                                input.RoomModel.RoomID = refRoomId;

                                for (var i = 0; i < attributList.Count; i++)
                                {
                                    var roomAttribute = new RoomAttributeModel();
                                    roomAttribute.CompanyID = input.RoomModel.CompanyID;
                                    roomAttribute.PropertyID = input.RoomModel.PropertyID;
                                    roomAttribute.AttributeID = attributList[i].AttributeID;
                                    roomAttribute.RoomID = input.RoomModel.RoomID;

                                    var raresult = await RoomAttributeRepository.InsertRoomAttribute(roomAttribute);
                                }

                                for (var i = 0; i < featureList.Count; i++)
                                {
                                    var roomFeature = new RoomFeatureModel();
                                    roomFeature.CompanyID = input.RoomModel.CompanyID;
                                    roomFeature.PropertyID = input.RoomModel.PropertyID;
                                    roomFeature.FeatureID = featureList[i].FeatureID;
                                    roomFeature.RoomID = input.RoomModel.RoomID;

                                    var rfresult = await RoomFeatureRepository.InsertRoomFeature(roomFeature);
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
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRoom", spResult.Message));
                        }
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRoom", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Room Update

        [Authorize]
        [HttpPost]
        [Route("UpdateRoom")]
        [RoleCheck(MenuName = Constants.MenuName.RoomSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateRoom([FromForm] RoomViewModel inputModel)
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

                if (string.IsNullOrEmpty(inputModel.RoomModel.UpdatedBy))
                {
                    inputModel.RoomModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.RoomModel.CompanyID))
                {
                    inputModel.RoomModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                var spResult = new ApiResult();
                var roomType = new SearchRoomTypeModel();
                var noOfBeds = new RoomTypeViewModel();

                roomType.RoomTypeID = inputModel.RoomModel.RoomTypeID;
                roomType.CompanyID = inputModel.RoomModel.CompanyID;
                var spresult1 = await RoomTypesRepository.GetRoomTypeByID(roomType);
                noOfBeds = spresult1.Data;
                spResult = await RoomRepository.UpdateRoom(inputModel.RoomModel);

                var attributList = new List<AttributesModel>();
                attributList = inputModel.AttrbuteList.Where(c => c.IsAttributeChecked == true).ToList();

                var featureList = new List<FeaturesModel>();
                featureList = inputModel.FeatureList.Where(c => c.IsFeatureChecked == true).ToList();

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.RoomModel.RoomID))
                        {
                            var deleteAttribute = await RoomAttributeRepository.DeleteRoomAttribute(inputModel.RoomModel.RoomID, null);
                            if (deleteAttribute != null)
                            {
                                if (deleteAttribute.Success)
                                {
                                    for (var i = 0; i < attributList.Count; i++)
                                    {
                                        var roomAttribute = new RoomAttributeModel();
                                        roomAttribute.CompanyID = inputModel.RoomModel.CompanyID;
                                        roomAttribute.PropertyID = inputModel.RoomModel.PropertyID;
                                        roomAttribute.AttributeID = attributList[i].AttributeID;
                                        roomAttribute.RoomID = inputModel.RoomModel.RoomID;

                                        var raresult = await RoomAttributeRepository.InsertRoomAttribute(roomAttribute);
                                    }

                                }
                            }
                            var deleteFeature = await RoomFeatureRepository.DeleteRoomFeature(inputModel.RoomModel.RoomID, null);
                            if (deleteFeature != null)
                            {
                                if (deleteFeature.Success)
                                {
                                    for (var i = 0; i < featureList.Count; i++)
                                    {
                                        var roomFeature = new RoomFeatureModel();
                                        roomFeature.CompanyID = inputModel.RoomModel.CompanyID;
                                        roomFeature.PropertyID = inputModel.RoomModel.PropertyID;
                                        roomFeature.FeatureID = featureList[i].FeatureID;
                                        roomFeature.RoomID = inputModel.RoomModel.RoomID;

                                        var rfresult = await RoomFeatureRepository.InsertRoomFeature(roomFeature);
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRoom", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRoom", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Room Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteRoom")]
        [RoleCheck(MenuName = Constants.MenuName.RoomSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteRoom(String RoomId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };

                var spResult = await RoomRepository.DeleteRoom(RoomId, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteRoom", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteRoom", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Get Room By Id 

        [Authorize]
        [HttpPost]
        [Route("GetRoomByID")]
        public async Task<ActionResult<ApiResult>> GetRoomByID(SearchRoomVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RoomRepository.GetRoomByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new RoomsModel() : spResult.Data as RoomsModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Room All List 

        [Authorize]
        [HttpPost]
        [Route("GetRoomCreateAllList")]
        public async Task<ActionResult<ApiResult>> GetRoomCreateAllList(SearchRoomVM input)
        {
            try
            {
                var RoomAllList = new RoomViewModel();
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };



                var roomType = new SearchRoomTypeModel();
                roomType.CompanyID = input.CompanyID;
                roomType.PropertyID = input.PropertyID;
                var spResult = await RoomTypesRepository.GetRoomTypesList(roomType);
                RoomAllList.Roomtype = spResult.Data;

                var wingList = new SearchWingVM();
                wingList.CompanyID = input.CompanyID;
                wingList.PropertyID = input.PropertyID;
                wingList.PageNum = 1;
                wingList.PageSize = 100;
                var spResult1 = await WingRepository.GetWingList(wingList);
                RoomAllList.WingList = spResult1.Data;

                var attributeList = new SearchAttributesVM();
                attributeList.CompanyID = input.CompanyID;
                attributeList.PropertyID = input.PropertyID;
                attributeList.PageNum = 1;
                attributeList.PageSize = 100;
                var spResult2 = await AttributesRepository.GetAttributeList(attributeList);
                RoomAllList.AttrbuteList = spResult2.Data;

                var featureList = new SearchFeaturesVM();
                featureList.CompanyID = input.CompanyID;
                featureList.PropertyID = input.PropertyID;
                featureList.PageNum = 1;
                featureList.PageSize = 100;
                var spResult3 = await FeaturesRepository.GetFeatureList(featureList);
                RoomAllList.FeatureList = spResult3.Data;
                bool IsError = true;
                if (!String.IsNullOrEmpty(input.RoomID))
                {
                    var wingFloorList = new SearchWingFloorVM();
                    wingFloorList.CompanyID = input.CompanyID;
                    wingFloorList.PropertyID = input.PropertyID;
                    wingFloorList.WingID = input.WingID;
                    wingFloorList.PageNum = 1;
                    wingFloorList.PageSize = 100;
                    var spResult7 = await WingFloorRepository.GetWingFloorList(wingFloorList);
                    RoomAllList.WingFloorList = spResult7.Data;


                    var roomVM = new SearchRoomVM();
                    roomVM.CompanyID = input.CompanyID;
                    roomVM.PropertyID = input.PropertyID;
                    roomVM.RoomID = input.RoomID;
                    roomVM.PageNum = 1;
                    roomVM.PageSize = 100;
                    var spResult4 = await RoomRepository.GetRoomByID(roomVM);
                    RoomAllList.RoomModel = spResult4.Data;

                    var roomAtttribute = new RoomAttributeModel();
                    roomAtttribute.CompanyID = input.CompanyID;
                    roomAtttribute.PropertyID = input.PropertyID;
                    roomAtttribute.RoomID = input.RoomID;
                    var spResult5 = await RoomAttributeRepository.GetRoomAttributeList(roomAtttribute);
                    var attributesList = spResult5.Data as List<RoomAttributeModel>;
                    for (var i = 0; i < RoomAllList.AttrbuteList.Count; i++)
                    {
                        bool IsFind = attributesList.Where(c => c.AttributeID == RoomAllList.AttrbuteList[i].AttributeID).Any();
                        RoomAllList.AttrbuteList[i].IsAttributeChecked = IsFind;
                    }

                    var roomFeature = new RoomFeatureModel();
                    roomFeature.CompanyID = input.CompanyID;
                    roomFeature.PropertyID = input.PropertyID;
                    roomFeature.RoomID = input.RoomID;
                    var spResult6 = await RoomFeatureRepository.GetRoomFeatureList(roomFeature);
                    var featureList1 = spResult6.Data as List<RoomFeatureModel>;
                    for (var i = 0; i < RoomAllList.FeatureList.Count; i++)
                    {
                        bool IsFind = featureList1.Where(c => c.FeatureID == RoomAllList.FeatureList[i].FeatureID).Any();
                        RoomAllList.FeatureList[i].IsFeatureChecked = IsFind;
                    }

                    if (spResult4 == null || spResult5 == null || spResult6 == null)
                    {
                        if (!spResult4.Success || !spResult5.Success || !spResult6.Success)
                        {
                            IsError = false;
                        }

                    }
                }
                if (spResult != null || spResult1 != null || spResult2 != null || spResult3 != null)
                {
                    if (spResult.Success || spResult1.Success || spResult2.Success || spResult3.Success || IsError)
                    {
                        result.Success = true;
                        result.Data = RoomAllList;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = "Please Check Error in One of List ";
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomCreateAllList", "Please Check Error in One of List "));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomCreateAllList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region BedList 

        [Authorize]
        [HttpPost]
        [Route("GetBedList")]
        public async Task<ActionResult<ApiResult>> GetBedList(string RoomID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RoomRepository.GetBedList(RoomID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<RoomsModel>() : spResult.Data as List<RoomsModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetBedList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetBedList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Copy Room 

        [Authorize]
        [HttpPost]
        [Route("CopyRoom")]
        public async Task<ActionResult<ApiResult>> CopyRoom([FromForm]CopyRoomModel model)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.CopyRoom
                };

                int fromRoom = int.Parse(model.FromRoomNo);
                int toRoom = int.Parse(model.ToRoomNo);

                List<RoomsModel> roomList = new List<RoomsModel>();
                RoomsModel roomModel = new RoomsModel();
                var spResult = await RoomRepository.GetBedList(model.RoomId);
                roomList = spResult.Data;
                for (var j = fromRoom; j <= toRoom; j++)
                {
                    string roomId = null;
                    string refRoomId = null;

                    for (var i = 0; i < roomList.Count; i++)
                    {
                        roomList[i].RoomNo = $"{j.ToString()} - {Constants.GeneralDataList.RomanNumber[i]}";
                        roomList[i].RefRoomID = refRoomId;
                        roomList[i].KeyNo = j.ToString();
                        var spResult1 = await RoomRepository.InsertRoom(roomList[i]);
                        roomId = spResult1.Data;
                        if (i == 0)
                        {
                            refRoomId = Convert.ToString(roomId);
                        }

                        if (model.IsAttributeSelected && i == 0)
                        {
                            List<RoomAttributeModel> roomAttributeList = new List<RoomAttributeModel>();
                            var roomAttribute = new RoomAttributeModel();
                            roomAttribute.RoomID = model.RoomId;
                            roomAttribute.CompanyID = model.CompanyID;
                            roomAttribute.PropertyID = model.PropertyID;

                            var spResult2 = await RoomAttributeRepository.GetRoomAttributeList(roomAttribute);
                            roomAttributeList = spResult2.Data;

                            for (var a = 0; a < roomAttributeList.Count; a++)
                            {
                                roomAttributeList[a].RoomID = roomId;
                                var spResult3 = await RoomAttributeRepository.InsertRoomAttribute(roomAttributeList[a]);
                            }
                        }
                        if (model.IsFeatureSelected && i == 0)
                        {
                            List<RoomFeatureModel> roomFeatureList = new List<RoomFeatureModel>();
                            var roomFeature = new RoomFeatureModel();
                            roomFeature.RoomID = model.RoomId;
                            roomFeature.CompanyID = model.CompanyID;
                            roomFeature.PropertyID = model.PropertyID;

                            var spResult4 = await RoomFeatureRepository.GetRoomFeatureList(roomFeature);
                            roomFeatureList = spResult4.Data;

                            for (var b = 0; b < roomFeatureList.Count; b++)
                            {
                                roomFeatureList[b].RoomID = roomId;
                                var spResult3 = await RoomFeatureRepository.InsertRoomFeature(roomFeatureList[b]);
                            }
                        }

                        if (spResult1 != null)
                        {
                            if (spResult1.Success)
                            {
                                result.Success = true;
                                result.Data = spResult1.Data;
                            }
                            else
                            {
                                result.Success = false;
                                result.Message = spResult1.Message;
                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CopyRoom", spResult1.Message));
                            }
                        }
                    }

                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CopyRoom", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
        #region Room List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetRoomListDDL")]
        public async Task<ActionResult<ApiResult>> GetRoomListDDL(SearchRoomVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RoomRepository.GetRoomList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<RoomsModel>() : spResult.Data as List<RoomsModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }


        [Authorize]
        [HttpPost]
        [Route("GetCalculateAllVacantRoom")]
        public async Task<ActionResult<ApiResult>> GetCalculateAllVacantRoom(SearchCalculateAllVacantRoomVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);

                var spResult = await RoomRepository.GetCalculateAllVacantRoom(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCalculateAllVacantRoom", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllVacantRoom", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [Authorize]
        [HttpPost]
        [Route("GetAllVacantRoom")]
        public async Task<ActionResult<ApiResult>> GetAllVacantRoom(SearchGetAllVacantRoomVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);

                var spResult = await RoomRepository.GetAllVacantRoom(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllVacantRoom", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllVacantRoom", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}
