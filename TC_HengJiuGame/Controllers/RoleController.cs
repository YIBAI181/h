using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers
{
    [LoginFitterController]
    public class RoleController : Controller
    {
        HengJiuGameEntities db = new HengJiuGameEntities();
        ReturnJsonListData listdata = new ReturnJsonListData();
        ReturnJsonData JsonData = new ReturnJsonData();
        // GET: Role
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Upload(Guid id)
        {
            ViewBag.RoleID = id;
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
        /// 
        public ActionResult GetList(int page, int limit, string name, string code)
        {
            var list = db.V_RoleMenus.ToList();


            if (!string.IsNullOrEmpty(name))
            {
                list =list.Where(a => a.RoleName.Contains(name)).ToList();
            }

            if (!string.IsNullOrEmpty(code))
            {
                list = list.Where(a => a.RoleCode.Contains(code)).ToList();
            }
            
            var offset = (page - 1) * limit;
            var newlist = list.OrderByDescending(a => a.CreateDate).Skip(offset).Take(limit).ToList();

            listdata.code = 0;
            listdata.msg = "";
            listdata.count = list.Count;
            listdata.data = newlist;
            return Json(listdata, JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// 添加和修改
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public ActionResult Save(Role role)
        {
            try
            {
                if (role.ID!= Guid.Empty)
                {
                    var data = db.Role.Find(role.ID);

                    data.RoleName = role.RoleName;
                    data.RoleCode = role.RoleCode;
                    data.ModifyDate = DateTime.Now;

                    db.Entry(data).State = System.Data.Entity.EntityState.Modified;

                }
                else
                {
                    role.ID = Guid.NewGuid();
                    role.ModifyDate = DateTime.Now;
                    role.CreateDate = DateTime.Now;

                    db.Role.Add(role);
                }

                if (db.SaveChanges() > 0)
                {
                    JsonData.code = 0;
                    JsonData.msg = "提交成功";
                }
                else
                {
                    JsonData.code = 1;
                    JsonData.msg = "添加失败";
                }
            }
            catch (Exception ex)
            {
                JsonData.code = 1;
                JsonData.msg = "添加失败" + ex.Message;
            }

            return Json(JsonData, JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public ActionResult Delete(Guid? ID)
        {
            var model = db.Role.Find(ID);
            //真删除
            db.Role.Remove(model);

            if (db.SaveChanges() > 0)
            {
                JsonData.code = 0;
                JsonData.msg = "删除成功";
            }
            else
            {
                JsonData.code = 1;
                JsonData.msg = "删除失败";
            }

            return Json(JsonData, JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// 保存选中项
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public ActionResult SaveRoleMenus(Guid? rid, string ids)
        {
            try
            {
                if (rid == null || rid == Guid.Empty)
                {
                    JsonData.code = 1;
                    JsonData.msg = "请刷新页面，重新选角色";
                }

                var mlist = db.RoleResourceModule.Where(a => a.RoleID == rid).ToList();
                if (mlist.Count > 0)
                {
                    db.RoleResourceModule.RemoveRange(mlist);
                }
                if (!string.IsNullOrEmpty(ids))
                {

                    List<RoleResourceModule> list = new List<RoleResourceModule>();


                    var idList = ids.Split(',');
                    foreach (var item in idList)
                    {
                        RoleResourceModule entity = new RoleResourceModule();
                        entity.ID = Guid.NewGuid();
                        entity.RoleID = rid;
                        entity.ResourceModuleId = Guid.Parse(item);
                        list.Add(entity);
                    }
                    db.RoleResourceModule.AddRange(list);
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
                }
                else
                {
                    JsonData.code = 1;
                    JsonData.msg = "请先选择菜单";
                }
            }
            catch (Exception ex)
            {

                JsonData.code = 1;
                JsonData.msg = "设置失败:" + ex.Message;
            }


            return Json(JsonData, JsonRequestBehavior.AllowGet);
        }







        /// <summary>
        /// 页面表单查询
        /// </summary>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="name"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public ActionResult RoleList(int page, int limit,Guid rid)
        {
            var newTreeList = new List<TreeListData>();
            var list = db.SystemResourceModule.Where(a => a.ParentID == Guid.Empty).ToList();
            var rolelist = db.RoleResourceModule.Where(a => a.RoleID == rid).ToList();
            foreach (var item in list)
            {
                TreeListData treeList = new TreeListData();
                treeList.id = item.ID;
                treeList.name = item.ModuleName;
                treeList.code = item.ModuleCode;
                treeList.parentId = item.ParentID;
                treeList.type = item.Type;
                treeList.url = item.Url;
                treeList.LAY_CHECKED = rolelist.Where(a => a.ResourceModuleId == item.ID).ToList().Count > 0 ? true : false;
                treeList.isParent = db.SystemResourceModule.Where(a => a.ParentID == item.ID).ToList().Count > 0 ? true : false;
                treeList.children = BindTree(list, item.ID,rid);
                newTreeList.Add(treeList);
            }
            listdata.code = 0;
            listdata.count = newTreeList.Count;
            listdata.data = newTreeList;

            return Json(listdata, JsonRequestBehavior.AllowGet);


        }
        /// <summary>
        /// 递归
        /// </summary>
        /// <returns></returns>
        public List<object> BindTree(List<SystemResourceModule> list, Guid ID, Guid rid)
        {
            List<object> treedata = new List<object>();
            var rolelist = db.RoleResourceModule.Where(a => a.RoleID == rid).ToList();
            var chlildList = db.SystemResourceModule.Where(a => a.ParentID == ID).ToList();
            foreach (var item in chlildList)
            {
                TreeListData treeList = new TreeListData();
                treeList.id = item.ID;
                treeList.name = item.ModuleName;
                treeList.code = item.ModuleCode;
                treeList.parentId = item.ParentID;
                treeList.type = item.Type;
                treeList.url = item.Url;
                treeList.LAY_CHECKED = rolelist.Where(a => a.ResourceModuleId == item.ID).ToList().Count > 0 ? true : false;
                treeList.isParent = db.SystemResourceModule.Where(a => a.ParentID == item.ID).ToList().Count > 0 ? true : false;
                treeList.children = BindTree(chlildList, item.ID, rid);
               /* if (treeList.isParent ==true)
                {
                    treeList.children = BindTree(chlildList, item.ID,rid);
                }*/
                
                treedata.Add(treeList);
            }
            return treedata;
        }
        /// <summary>
        /// 返回树状格式的实体数据
        /// </summary>
        /// <returns></returns>
        public class TreeListData
        {
            public Guid id { get; set; }
            public string name { get; set; }
            public string code { get; set; }
            public string url { get; set; }
            public int? type { get; set; }
            public Guid? parentId { get; set; }
            public IEnumerable<object> children { get; set; }
            public bool isParent { get; set; }
            public bool LAY_CHECKED { get; set; }
    }

    }
}