 using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers
{
    public class LoginFitterController : ActionFilterAttribute
    {
        /*public static T_Users t = null;*/
        // GET: LoginFitter
        /*public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var sessionInfo = System.Web.HttpContext.Current.Session["T_Users"];
            if (sessionInfo != null)
            {
                T_Users t_Users = sessionInfo as T_Users;

                t = t_Users;
            }
            else
            {
                filterContext.Result = new RedirectResult("/Login/Index");
            }
        }*/
        public static Users t = null;
        // GET: LoginFitter
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var sessionInfo = System.Web.HttpContext.Current.Session["Users"];
            if (sessionInfo != null)
            {
                Users t_Users = sessionInfo as Users;

                t = t_Users;
            }
            else
            {
                filterContext.Result = new RedirectResult("/Login/Index");
            }
        }
    }
}