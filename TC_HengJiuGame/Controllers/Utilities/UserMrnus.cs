using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers.Utilities
{
    public class UserMrnus
    {
        public static HengJiuGameEntities db = new HengJiuGameEntities();
        /// <summary>
        /// 根据当前用户，获取当前用户的菜单
        /// </summary>
        /// <returns></returns>
        public static List<V_UserMenus> GetMenusList()
        {
            List<V_UserMenus> muList = new List<V_UserMenus>();
            var usersession = System.Web.HttpContext.Current.Session["Users"];
            if (usersession != null)
            {
                var currentInfo = usersession as Users;
                if (currentInfo != null)
                {
                    var list = db.V_UserMenus.Where(a => a.UserCode == currentInfo.UserCode).ToList();
                    muList.AddRange(list);
                }
            }
            return muList;
        } 
    }
}