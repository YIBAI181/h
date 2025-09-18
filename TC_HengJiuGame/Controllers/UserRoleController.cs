using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers
{
    [LoginFitterController]
    public class UserRoleController : Controller
    {
        // GET: UserRole
        HengJiuGameEntities db = new HengJiuGameEntities();
        ReturnJsonListData listdata = new ReturnJsonListData();
        ReturnJsonData JsonData = new ReturnJsonData();

        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="name"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public ActionResult GetList(int page, int limit, string name, string code)
        {
            var list = from u in db.Users
                       join ur in db.UserRole on u.ID equals ur.UserID into userRoleGroup
                       from ur in userRoleGroup.DefaultIfEmpty()
                       join r in db.Role on ur.RoleID equals r.ID into roleGroup
                       from r in roleGroup.DefaultIfEmpty()
                       select new
                       {
                           UserID = u.ID,
                           UserCode = u.UserCode,
                           UserName = u.UserName,
                           CreateDate = u.CreateDate,
                           RoleName = r.RoleName ?? "无角色"
                       };

            var offset = (page - 1) * limit;
            var newlist = list.OrderByDescending(a => a.CreateDate).Skip(offset).Take(limit).ToList();

            listdata.code = 0;
            listdata.count = list.Count();
            listdata.data = newlist;
            return Json(listdata, JsonRequestBehavior.AllowGet);
        }
        public ActionResult SetRoleInfo(Guid rid,Guid uid)
        {
            var mlist = db.UserRole.Where(a => a.RoleID == rid).ToList();
            if (mlist.Count > 0)
            {
                db.UserRole.RemoveRange(mlist);
            }

            UserRole userrole = new UserRole();
            userrole.ID = Guid.NewGuid();
            userrole.RoleID = rid;
            userrole.UserID = uid;

            db.UserRole.Add(userrole);
            if (db.SaveChanges() > 0)
            {
                JsonData.code = 0;
                JsonData.msg = "设置成功";
            }
            else
            {
                JsonData.code = 0;
                JsonData.msg = "设置失败";
            }
            return Json(JsonData, JsonRequestBehavior.AllowGet);
        }

    }
}