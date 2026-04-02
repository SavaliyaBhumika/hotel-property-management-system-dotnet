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
    [Route("api/v1/ReservationMember")]
    [ApiController]
    public class ReservationMemberController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public ReservationMemberController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, System.Security.Claims.ClaimsPrincipal principal)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        [Authorize]
        [HttpPost]
        [Route("UpdateMemBankDetailID")]
        public async Task<ActionResult<ApiResult>> UpdateMemBankDetailID([FromForm] ReservationMemberModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.InternalServerError
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);

                if (!string.IsNullOrEmpty(input.ReservationID) && !string.IsNullOrEmpty(input.MemberID))
                {
                    var spReservation = await ReservationMemberRepository.GetByReservationAndMemberID(input.ReservationID, input.MemberID, input.CompanyID, input.PropertyID);

                    if (spReservation != null)
                    {
                        if (spReservation.Success)
                        {

                            if (spReservation.Data != null)
                            {
                                ReservationMemberModel ReservationMember = spReservation.Data as ReservationMemberModel;
                                if (ReservationMember != null && !string.IsNullOrEmpty(ReservationMember.ResMemberID))
                                {
                                    ReservationMember.MemBankDetailID = input.MemBankDetailID;

                                    var spResult = await ReservationMemberRepository.Update(ReservationMember);

                                    if (spResult != null)
                                    {
                                        if (spResult.Success)
                                        {
                                            result.Success = true;
                                            result.Message = Constants.CommonErrorMessage.RecordUpdate;
                                        }
                                        else
                                        {
                                            result.Success = false;
                                            result.Message = spResult.Message;
                                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateMemBankDetailID", result.Message));

                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateMemBankDetailID", result.Message));
                return Ok(result);
            }
        }
    }
}
