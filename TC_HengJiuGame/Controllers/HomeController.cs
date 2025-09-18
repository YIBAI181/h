using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers
{
    [LoginFitterController]
    public class HomeController : Controller
    {
        HengJiuGameEntities db = new HengJiuGameEntities(); 
        ReturnJsonData returnJsonData = new ReturnJsonData();
        public ActionResult Index()
        {


            ViewBag.UserModel = LoginFitterController.t;
            return View();
        }
        public ActionResult Revise()
        {
            ViewBag.UserModel = LoginFitterController.t;
            return View();

        }
        //修改功能
        public ActionResult Revision(Users t_Users)
        {
            try
            {
                var user = db.Users.Find(t_Users.ID);

                user.CreateDate = DateTime.Now;

                user.UserCode = t_Users.UserCode;
                user.UserName = t_Users.UserName;
                user.Sex = t_Users.Sex;
                user.BirthDay = t_Users.BirthDay;
                user.NativePlace = t_Users.NativePlace;
                user.Address = t_Users.Address;
                user.Email = t_Users.Email;
                user.Tel = t_Users.Tel;
                user.JobId = t_Users.JobId;
                user.OrgID = t_Users.OrgID;


                db.Entry(user).State = System.Data.Entity.EntityState.Modified;

                if (db.SaveChanges() > 0)
                {
                    Session["Users"] = user;
                    returnJsonData.code = 0;
                    returnJsonData.msg = "修改成功";

                }
                else
                {
                    returnJsonData.code = 1;
                    returnJsonData.msg = "修改失败";
                }

            }
            catch (Exception ex)
            {
                returnJsonData.code = 1;
                returnJsonData.msg = "修改失败" + ex.Message;
            }

            return Json(returnJsonData, JsonRequestBehavior.AllowGet);
        }
        //退出
        public ActionResult Exit()
        {
            var sessionInfo = System.Web.HttpContext.Current.Session["Users"];

            if (sessionInfo != null)
            {
                Session.Remove("Users");
                returnJsonData.code = 0;
                returnJsonData.msg = "退出成功"; // 修正提示信息
            }
            else
            {
                returnJsonData.code = 1;
                returnJsonData.msg = "未登录或会话已过期"; // 修正提示信息
            }

            return Json(returnJsonData, JsonRequestBehavior.AllowGet);


        }
        //修改密码
        public ActionResult Pwd()
        {
            ViewBag.UserModel = LoginFitterController.t;
            return View();
        }

        public ActionResult PassWord(Users t_Users,string oldPassWord, string newPassword)
        {
           
                var user = db.Users.Find(t_Users.ID);
                if (oldPassWord == user.Password)
                {
                    if (oldPassWord == newPassword)
                    {
                        returnJsonData.code = 1;
                        returnJsonData.msg = "原密码与新密码不能相同";
                    }
                    else
                    {
                        user.Password = newPassword;

                        db.Entry(user).State = System.Data.Entity.EntityState.Modified;

                        if (db.SaveChanges() > 0)
                        {
                            Session["Users"] = user;
                            returnJsonData.code = 0;
                            returnJsonData.msg = "修改成功";

                        }
                        else
                        {
                            returnJsonData.code = 1;
                            returnJsonData.msg = "修改失败";
                        }

                    }
                }
                else
                {
                    returnJsonData.code = 1;
                    returnJsonData.msg = "原密码输入错误"; // 修正提示信息
                }

                return Json(returnJsonData, JsonRequestBehavior.AllowGet);
        }

    }




}