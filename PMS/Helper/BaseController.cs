using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PMS.Models;
using DBconnection.Helpers;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using DBconnection.Model;
using Common.Helpers;
using System.Security.Claims;

namespace PMS.Helper
{

    public class BaseController : Controller
    {
        //private readonly IHttpContextAccessor _httpContextAccessor;
        //public BaseController(IHttpContextAccessor httpContextAccessor)
        //{
        //    _httpContextAccessor = httpContextAccessor;
        //}
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var allCookie = HttpContext.Request.Cookies;
            string companyid = allCookie["CompanyID"];
            string userid = allCookie["UserId"];
            //string companyid = HttpContext.Session.getCompanyID();
            //string userid = HttpContext.Session.getUserID();

            if (!string.IsNullOrEmpty(companyid) && !string.IsNullOrEmpty(userid))
            {
                //header controller name
                var headerMenuControllerList = new string[] { "Company" }.ToList();

                Controller controller = filterContext.Controller as Controller;
                var controllerName = controller.RouteData.Values["controller"];
                string actionName = controller.RouteData.Values["action"] as string;
                Type returnType = controller.GetType().GetMethod(actionName).ReturnType;
                if (returnType.Name == "IActionResult")
                { 
                    var baseViewModel = new BaseViewModel();
                    if (controller != null)
                    {
                        controller.TempData["HeaderMenu"] = baseViewModel;

                        //header menu set
                        if (headerMenuControllerList.Contains(controllerName))
                        {
                            //baseViewModel.Header = new string[] { "Item Category Setup", "Item Management", "Ratecard Setup", "Add Ons Services", "Company Master", "Reports" }.ToList();
                            controller.TempData["HeaderMenu"] = baseViewModel;
                        }

                        //active menu set
                        if (baseViewModel.GeneralMenuForControllers.Contains(controllerName))
                        {
                            baseViewModel.ActiveMenuName = "General";
                        }
                        if (baseViewModel.UserSetupMenuForControllers.Contains(controllerName))
                        {
                            baseViewModel.ActiveMenuName = "UserSetup";
                        }
                        if (baseViewModel.CommunicationSetup.Contains(controllerName))
                        {
                            baseViewModel.ActiveMenuName = "CommunicationSetup";
                        }
                        if (baseViewModel.Setup.Contains(controllerName))
                        {
                            baseViewModel.ActiveMenuName = "Setup";
                        }
                        if (baseViewModel.ServiceSetup.Contains(controllerName))
                        {
                            baseViewModel.ActiveMenuName = "ServiceSetup";
                        }
                        if (baseViewModel.RateSetup.Contains(controllerName))
                        {
                            baseViewModel.ActiveMenuName = "RateSetup";
                        }
                        if (baseViewModel.ReservationSetup.Contains(controllerName))
                        {
                            baseViewModel.ActiveMenuName = "ReservationSetup";
                        }
                    }
                }
            }
            else
            {
                filterContext.Result = new RedirectToRouteResult(
                                     new RouteValueDictionary
                                        {
                                            {"controller", "Login"},
                                            {"action", "Login"}
                                        }
                                    );
                return;
            }

        }

 
        public PartialViewResult DocumentViewer(DocumentModel input)
        {
            return PartialView("_documentViewer", input);
        }
    }

}