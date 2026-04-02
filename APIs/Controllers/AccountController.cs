using Common.Helpers;
using Dapper;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace APIs.Controllers
{
    [Route("api/v1/Account")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        private readonly IEmailService _emailService;
        private readonly IHostingEnvironment _hostingEnvironment;



        public AccountController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, System.Security.Claims.ClaimsPrincipal principal, IEmailService emailService, IHostingEnvironment hostingEnvironment)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _emailService = emailService;
            _hostingEnvironment = hostingEnvironment;


        }

        #region Login

        [AllowAnonymous]
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody]LoginModel login)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.ErrorMessage.InvalidUserNameOrPassword
            };

            try
            {
                string apiURLPath = Convert.ToString(Request.Path.Value);

                var spResult = await LoginRepository.GetUserLogin(login.UserName, Utilities.Encrypt(login.Password, Constants.EncryptionKey));

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        var userLoginResult = spResult.Data as LoginResultVM;
                        if (userLoginResult.IsActive.HasValue && userLoginResult.IsActive.Value == false)
                        {
                            result.Success = false;
                            result.Message = Constants.ErrorMessage.AccountIsNotActivated;
                            return Ok(result);
                        }
                        userLoginResult.ExpiresIn = Constants.TOKEN_EXPIRES_IN;
                        var tokenString = GenerateJSONWebToken(userLoginResult);
                        userLoginResult.Access_Token = tokenString;

                        result.Success = true;
                        result.Message = "Login Successfully.";
                        result.Data = userLoginResult;

                        login.Password = Utilities.Encrypt(login.Password, Constants.EncryptionKey);
                        //var actionLoginLog = ActionLogRepository.InsertActionLogForAll(userLoginResult.CompanyID, userLoginResult.DefaultPropertyID, userLoginResult.UserID, userLoginResult.AssociationID, userLoginResult.AssociationType_Term, clsCommon.GetEnumDescription(Enums.OperationTypeTerm.SELECT), "", null, login, "usr_user", apiURLPath, "usr_User_UserAuthorization", null);
                    }
                    else
                    {
                        result.Message = spResult.Message;
                        result.Success = false;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "login", spResult.Message));
                    }
                }

            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Success = false;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "login", result.Message));

            }
            return Ok(result);
        }


        private string GenerateJSONWebToken(LoginResultVM loginResult)
        {
            return GenerateJSONWebToken(loginResult.UserID, loginResult.CompanyID, loginResult.DefaultPropertyID, loginResult.UserName, loginResult.EMail, loginResult.ExpiresIn, loginResult.Roles);
        }

        private string GenerateJSONWebToken(string userID, string companyID, string propertyID, string userName, string email, long expiresIn, string roles)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(Constants.EncryptionKey);
            propertyID = (string.IsNullOrEmpty(propertyID) ? "" : propertyID);
            roles = (string.IsNullOrEmpty(roles) ? "" : roles); // "12e1b204-ba09-11eb-9273-1866da8a03e9,5f329723-c414-11eb-8b21-1866da8a03e9";

            IdentityModelEventSource.ShowPII = true;

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                   {
                        new Claim(ClaimTypes.Name, Convert.ToString(userName)),
                        new Claim(ClaimTypes.Email, Convert.ToString(email)),
                        new Claim("UserID", Convert.ToString(userID)),
                        new Claim("CompanyID", Convert.ToString(companyID)),
                        new Claim("PropertyID", propertyID),
                        new Claim("Roles", roles)
                   }),
                Expires = Utilities.GetCurrentDateTime().AddSeconds(expiresIn),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                NotBefore = Utilities.GetCurrentDateTime()
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        #endregion

        #region Forget Password

        [AllowAnonymous]
        [HttpPost]
        [Route("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(string UserName)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.ErrorMessage.InvalidUserNameOrPassword
            };

            try
            {
                var newPassword = RendomPasswordGenerater();

                StatusTermModel forgetPassword = new StatusTermModel();
                forgetPassword.TableName = "usr_user";
                forgetPassword.Primarykey = "UserName";
                forgetPassword.PrimarykeyValue = UserName;
                forgetPassword.UpdateColumnName = "Password";
                forgetPassword.UpdateColumnValue = Utilities.Encrypt(newPassword, Constants.EncryptionKey);

                var spResult = await CommonRepository.UpdateStatusTerm(forgetPassword);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        //var userDetail = await LoginRepository.GetUserLogin(UserName, Utilities.Encrypt(newPassword, Constants.EncryptionKey));
                        var toEmail = "";
                        toEmail = UserName;

                        var emailTempale = this.PrepareForogtPasswordEmailTemplate(newPassword);

                        string subject = "Resetting Your Password";

                        bool isEmailSend = await _emailService.SendEmailAsync(toEmail, subject, emailTempale, null);
                        if (isEmailSend)
                        {
                            result.Success = true;
                            result.Message = "Rendom Password Sent to Your Email.";
                            result.Data = spResult.Data;
                        }
                        else
                        {
                            result.Success = false;
                            result.Message = "Password Reset Fail Please Try Again";
                        }
                    }
                    else
                    {
                        result.Message = spResult.Message;
                        result.Success = false;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ForgetPassword", spResult.Message));
                    }
                }

            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Success = false;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "login", result.Message));

            }
            return Ok(result);
        }
        #endregion

        #region UserRole 

        [Authorize]
        [HttpPost]
        [Route("GetUserRole")]
        public async Task<ActionResult<ApiResult>> GetUserRole(SearchUserRoleVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
            try
            {
                var spResult = await LoginRepository.GetUserRole(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<UserRoleResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserRole", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserRole", result.Message));
                return Ok(result);
            }
        }

        #endregion


        #region Account List 

        [Authorize]
        [HttpPost]
        [Route("GetAccountList")]
        public async Task<ActionResult<ApiResult>> GetAccountList(SearchAccountVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

            if (string.IsNullOrEmpty(input.CompanyID))
            {
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            }
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await AccountRepository.GetAccountList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<AccountModel>() : spResult.Data as List<AccountModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountList", result.Message));
                return Ok(result);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("GetAccountListForAccount")]
        public async Task<ActionResult<ApiResult>> GetAccountListForAccount(SearchAccountVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                //var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                //input.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
                //input.PageNum = (int.Parse(Request.Form["start"].FirstOrDefault()) / input.PageSize + 1);
                //input.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                //input.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                //input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                //input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                ////var start = Request.Form["start"].FirstOrDefault();
                //var draw = Request.Form["draw"].FirstOrDefault();
                var spResult = await AccountRepository.GetAccountListForAccount(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<AccountModel>() : spResult.Data as List<AccountModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountListForAccount", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountListForAccount", result.Message));
                return Ok(result);
            }
        }


        #endregion

        #region Account Insert

        [Authorize]
        [HttpPost]
        [Route("InsertAccount")]
        public async Task<ActionResult<ApiResult>> InsertAccount([FromForm] AccountViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.account.CreatedBy))
                {
                    input.account.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.account.CompanyID))
                {
                    input.account.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                input.account.IsTAXFlat = false;

                var spResult = await AccountRepository.InsertAccount(input.account);

                if (spResult != null)
                {
                    string AccountID;

                    if (spResult.Success)
                    {
                        AccountID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(AccountID))
                        {
                            input.account.AcctID = AccountID;
                            var accountlist = new List<AccountTaxlistModel>();
                            accountlist = input.accountTaxList.Where(c => c.IsCheckedTaxes == true).ToList();

                            for (var i = 0; i < accountlist.Count; i++)
                            {

                                var accounttax = new AccountTaxModel();
                                accounttax.CompanyID = input.account.CompanyID;
                                accounttax.AcctID = input.account.AcctID;
                                accounttax.TAXAcctID = accountlist[i].AcctID;
                                accounttax.TAXRate = accountlist[i].TAXRate;
                                accounttax.AcctName = accountlist[i].AccountName;
                                var atresult = await AccountRepository.InsertAcountTax(accounttax);

                                if (atresult != null)
                                {
                                    if (atresult.Success)
                                    {
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Data = atresult.Message;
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAccount", result.Message));

                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAccount", result.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Account Update

        [Authorize]
        [HttpPost]
        [Route("UpdateAccount")]
        public async Task<ActionResult<ApiResult>> UpdateAccount([FromForm] AccountViewModel inputModel)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.account.UpdatedBy))
                {
                    inputModel.account.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.account.CompanyID))
                {
                    inputModel.account.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await AccountRepository.UpdateAccount(inputModel.account);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.account.AcctID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            var wfdresult = await AccountRepository.DeleteAccountTax(null, inputModel.account.AcctID, inputModel.account.UpdateLog);
                            var accountlist = new List<AccountTaxlistModel>();
                            accountlist = inputModel.accountTaxList.Where(c => c.IsCheckedTaxes == true).ToList();

                            for (var i = 0; i < accountlist.Count; i++)
                            {

                                var accounttax = new AccountTaxModel();
                                accounttax.CompanyID = inputModel.account.CompanyID;
                                accounttax.AcctID = inputModel.account.AcctID;
                                accounttax.TAXAcctID = accountlist[i].AcctID;
                                accounttax.TAXRate = accountlist[i].TAXRate;
                                accounttax.AcctName = accountlist[i].AccountName;
                                var atresult = await AccountRepository.InsertAcountTax(accounttax);

                                if (atresult != null)
                                {
                                    if (atresult.Success)
                                    {
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Data = atresult.Message;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Account Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteAccount")]
        public async Task<ActionResult<ApiResult>> DeleteAccount(string AccountId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };

            try
            {
                var wfdresult = await AccountRepository.DeleteAccountTax(null, AccountId, updateLog);
                var spResult = await AccountRepository.DeleteAccount(AccountId, updateLog);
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteAccount", result.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteAccount", result.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Get Account By Id 

        [Authorize]
        [HttpPost]
        [Route("GetAccountByID")]
        public async Task<ActionResult<ApiResult>> GetAccountByID(SearchAccountVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await AccountRepository.GetAccountByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new AccountModel() : spResult.Data as AccountModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountByID", result.Message));
                return Ok(result);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("GetAccountDataByID")]
        public async Task<ActionResult<ApiResult>> GetAccountDataByID(SearchAccountVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                AccountViewModel vm = new AccountViewModel();
                var spResult = await AccountRepository.GetAccountDataByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new AccountViewModel() : spResult.Data as AccountViewModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountdataByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountdataByID", result.Message));
                return Ok(result);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("GetSubAccountDataByID")]
        public async Task<ActionResult<ApiResult>> GetSubAccountDataByID(SearchAccountVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await AccountRepository.GetSubAccountDataByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new SubAccountList() : spResult.Data as SubAccountList;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetSubAccountdataByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetSubAccountdataByID", result.Message));
                return Ok(result);
            }
        }
        #endregion


        [Authorize]
        [HttpPost]
        [Route("ReGenerateToken")]
        public ActionResult<ApiResult> ReGenerateToken(TokeModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.ErrorMessage.PropertyIDRequired
            };

            try
            {
                var roleInput = new SearchRoleByUserVM();
                roleInput.CompanyID = input.CompanyID;
                roleInput.PropertyID = input.DefaultPropertyID;
                roleInput.UserID = input.UserID;

                var spResult = UserRoleRepository.GetUserRoleIDsByUser(roleInput).Result;

                if (!spResult.Success)
                {
                    input.Roles = string.Empty;
                }
                else
                {
                    input.Roles = (spResult.Data == null ) ? string.Empty : spResult.Data as string;
                }
                input.ExpiresIn = Constants.TOKEN_EXPIRES_IN;
                result.Success = true;
                result.Message = Constants.TokenRefereshSuccess;

                var refreshTokenResult = new RefreshTokenResult
                {
                    Token = GenerateJSONWebToken(input.UserID, input.CompanyID, input.DefaultPropertyID, input.EMail, input.EMail, Convert.ToInt32(input.ExpiresIn), input.Roles),
                    Roles = input.Roles
                };

                result.Data = refreshTokenResult;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Success = false;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ReGenerateToken", result.Message));
            }
            return Ok(result);
        }


        private string RendomPasswordGenerater()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[8];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            return new string(stringChars);
        }

        #region private function
        private string PrepareForogtPasswordEmailTemplate(string password)
        {
            StringBuilder template = new StringBuilder();
            string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
            string emailTemplatePath = string.Format("{0}/{1}", webRootPath, "EmailTemplate");
            string templateFile = string.Empty;

            templateFile = string.Format("{0}/{1}", emailTemplatePath, "ForgotPassword_EmailTemplate.html");

            using (StreamReader reader = System.IO.File.OpenText(templateFile))
            {
                template.Append(reader.ReadToEnd());
            }


            string logo = $"{this.Request.Scheme }://{this.Request.Host}{this.Request.PathBase}/EmailTemplate/logo.svg";
            string handshake = $"{this.Request.Scheme }://{this.Request.Host}{this.Request.PathBase}/EmailTemplate/handshake.png";

            template.Replace("##LOGO##", logo);
            template.Replace("##HANDSHAKE##", handshake);
            template.Replace("##PASSWORD##", password);

            return Convert.ToString(template);
        }
        #endregion
        [Authorize]
        [HttpPost]
        [Route("GetAccountTaxList")]
        public async Task<ActionResult<ApiResult>> GetAccountTaxList(SearchAccountVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                //bhumika
                var acctaxlist = new List<AccountModel>();

                List<AccountModel> acctaxlist1 = new List<AccountModel>();
                var spResult = await AccountRepository.GetAccountListForAccount(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        acctaxlist1 = spResult.Data;
                        result.Success = true;
                        acctaxlist = acctaxlist1.Where(c => c.AccountPurpose_Term == "TAX").ToList();

                        result.Data = acctaxlist == null ? new List<AccountModel>() : acctaxlist as List<AccountModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountTaxList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountTaxList", result.Message));
                return Ok(result);
            }
        }

        //[Authorize]
        //[HttpPost]
        //[Route("GetAccountTaxList")]
        //public async Task<ActionResult<ApiResult>> GetAccountTaxList(SearchAccountTaxVM input)
        //{
        //    var result = new ApiResult
        //    {
        //        Success = false,
        //        Message = Constants.CommonErrorMessage.NoRecordsFound
        //    };

        //    try
        //    {
        //        var spResult = await AccountRepository.GetAccountTaxList(input);

        //        if (spResult != null)
        //        {
        //            if (spResult.Success)
        //            {
        //                result.Success = true;
        //                result.Data = spResult.Data == null ? new AccountTaxList() : spResult.Data as AccountTaxList;

        //            }
        //            else
        //            {
        //                result.Success = false;
        //                result.Message = spResult.Message;
        //                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountTaxList", spResult.Message));
        //            }
        //        }

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Success = false;
        //        result.Message = ex.Message;
        //        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountTaxList", result.Message));
        //        return Ok(result);
        //    }
        //}

        [Authorize]
        [HttpPost]
        [Route("GetAccountTaxDataByID")]
        public async Task<ActionResult<ApiResult>> GetAccountTaxDataByID(SearchAccountTaxVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                AccountTaxViewModel vm = new AccountTaxViewModel();
                var spResult = await AccountRepository.GetAccountTaxDataByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        vm = spResult.Data;
                        if (vm.account == null)
                        {
                            vm.account = new AccountModel();
                        }
                        vm.account.AccountPurpose_Term = "TAX";
                        vm.account.ParentAcctGroupID = vm.ParentAccountList[0].Value;
                        vm.account.AcctGroupID = vm.subAccountList[0].Value;
                        vm.account.IsDefaultAccount = false;
                        vm.account.HardCodeNo = 4;
                        vm.account.IsTAXRefundable = true;
                        vm.account.CurrentBalance = 0;
                        vm.account.OpeningBalance = 0;
                        result.Success = true;
                        result.Data = vm == null ? new AccountTaxViewModel() : vm as AccountTaxViewModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountTaxdataByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountTaxdataByID", result.Message));
                return Ok(result);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("InsertAccountTax")]
        public async Task<ActionResult<ApiResult>> InsertAccountTax([FromForm] AccountTaxViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.account.CreatedBy))
                {
                    input.account.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.account.CompanyID))
                {
                    input.account.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (input.account != null)
                {
                    input.account.AccountPurpose_Term = "TAX";
                }
                var spResult = await AccountRepository.InsertAccount(input.account);

                if (spResult != null)
                {
                    string AccountID;

                    if (spResult.Success)
                    {
                        AccountID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(AccountID))
                        {
                            input.account.AcctID = AccountID;
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAccountTax", result.Message));

                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAccountTax", result.Message));
                return Ok(result);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("UpdateAccountTax")]
        public async Task<ActionResult<ApiResult>> UpdateAccountTax([FromForm] AccountTaxViewModel inputModel)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.account.UpdatedBy))
                {
                    inputModel.account.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.account.CompanyID))
                {
                    inputModel.account.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (inputModel.account != null)
                {
                    inputModel.account.AccountPurpose_Term = "TAX";
                }
                var spResult = await AccountRepository.UpdateAccount(inputModel.account);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.account.AcctID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }


        [Authorize]
        [HttpGet]
        [Route("DeleteAccountTax")]
        public async Task<ActionResult<ApiResult>> DeleteAccountTax(string AccountTaxId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };

            try
            {

                var spResult = await AccountRepository.DeleteAccount(AccountTaxId, updateLog);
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteAccountTax", result.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteAccountTax", result.Message));
                return Ok(result);
            }
        }
        [Authorize]
        [HttpPost]
        [Route("GetListByMOP")]
        public async Task<ActionResult<ApiResult>> GetListByMOP(SearchAccountByMOPVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            try
            {
                var spResult = await AccountRepository.GetListByMOP(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<AccountModel>() : spResult.Data as List<AccountModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetListByMOP", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountList", result.Message));
                return Ok(result);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("aatemp_insert")]
        public async Task<IActionResult> aatemp_insert()
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.InvalidRequest
            };

            try
            {
                var spResult = await LoginRepository.aatemp_insert();

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Message = Constants.CommonErrorMessage.RecordSave;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Message = Constants.CommonErrorMessage.InvalidRequest;
                        result.Success = false;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "aatemp_insert", spResult.Message));
                    }
                }

            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Success = false;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "aatemp_insert", result.Message));

            }
            return Ok(result);
        }
    }
}
  