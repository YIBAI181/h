using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers
{
    
    public class LoginController : Controller
    {

        HengJiuGameEntities db = new HengJiuGameEntities();

        ReturnJsonData returnJsonData = new ReturnJsonData(); 
        // GET: 登录视图
        public ActionResult Index()
        {
            
            
            return View();
        }
        //登陆验证
        public ActionResult VerifyLogin(Users model)
        {
           
            try
            {
                var entity = db.Users.Where(a => a.UserCode == model.UserCode && a.Password == model.Password).FirstOrDefault();
                if (entity != null)
                {
                    
                    returnJsonData.code = 0;
                    returnJsonData.msg = "登陆成功";
                    Session["Users"] = entity;
                }
                else
                {

                    returnJsonData.code = 1;
                    returnJsonData.msg = "登陆失败";
                }
            }
            catch (Exception ex)
            {
                returnJsonData.code = 1;
                returnJsonData.msg = "登陆失败," + ex.Message;
            }
            return Json(returnJsonData, JsonRequestBehavior.AllowGet);


        }
        public ActionResult Add()
        {
            
            return View();
        }
        //注册视图
        [HttpPost]
        public ActionResult Add(Users model)
        {
            try
            {
                var guid = db.Database.SqlQuery<Guid>("SELECT NEWID()").FirstOrDefault();
                model.ID = guid;
                model.Status = false;
                model.CreateDate = DateTime.Now;
                model.ModifyDate = DateTime.Now;

                db.Users.Add(model);
                if (db.SaveChanges() > 0)
                {
                    returnJsonData.code = 0;
                    returnJsonData.msg = "注册成功";
                    
                }
                else
                {
                    returnJsonData.code = 1;
                    returnJsonData.msg = "注册失败";
                }
            }
            catch(Exception ex)
            {
                returnJsonData.code = 1;
                returnJsonData.msg = "注册失败," + ex.Message;
            }
               

            return Json(returnJsonData, JsonRequestBehavior.AllowGet);

        }



    }
}

    
