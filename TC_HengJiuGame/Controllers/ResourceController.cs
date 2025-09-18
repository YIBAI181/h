using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers
{
    [LoginFitterController]
    public class ResourceController : Controller
    {
        HengJiuGameEntities db = new HengJiuGameEntities();
        ReturnJsonListData listdata = new ReturnJsonListData();
        ReturnJsonData JsonData = new ReturnJsonData();
        // GET: Resource
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// 查询
        /// </summary>
        /// <returns></returns>
        public ActionResult GetList(int page, int limit, string name, string code)
        {
            var newTreeList = new List<TreeListData>();
            var list = db.SystemResourceModule.Where(a => a.ParentID == Guid.Empty).ToList();
            foreach (var item in list)
            {
                TreeListData treeList = new TreeListData();
                treeList.id = item.ID;
                treeList.name = item.ModuleName;
                treeList.code = item.ModuleCode;
                treeList.parentId = item.ParentID;
                treeList.type = item.Type;
                treeList.url = item.Url;
                treeList.isParent = db.SystemResourceModule.Any(a=>a.ParentID==item.ID);
                treeList.children = BindTree(list, item.ID);
                newTreeList.Add(treeList);
            }
            listdata.code = 0;
            listdata.count = newTreeList.Count;
            listdata.data = newTreeList;

            return Json(listdata,JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// 递归
        /// </summary>
        /// <returns></returns>
        public List<object> BindTree(List<SystemResourceModule> list,Guid ID)
        {
            List<object> treedata = new List<object>();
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
                treeList.isParent = db.SystemResourceModule.Any(a => a.ParentID == item.ID);
                treeList.children = BindTree(chlildList, item.ID);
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
        }
        /// <summary>
        /// 顶级添加
        /// </summary>
        /// <returns></returns>
        public ActionResult Add(SystemResourceModule sys)
        {
            try
            {

                sys.ID = Guid.NewGuid();
                sys.Type = 0;
                sys.ParentID = Guid.Empty;

                db.SystemResourceModule.Add(sys);
                if (db.SaveChanges() > 0)
                {
                    listdata.code = 0;
                    listdata.msg = "添加成功";

                }
                else
                {
                    listdata.code = 1;
                    listdata.msg = "添加失败";
                }
            }
            catch (Exception ex)
            {
                listdata.code = 1;
                listdata.msg = "添加失败," + ex.Message;
            }


            return Json(listdata, JsonRequestBehavior.AllowGet);

        }
        /// <summary>
        /// 子集添加和修改
        /// </summary>
        /// <returns></returns>
        public ActionResult Save(SystemResourceModule sys)
        {
            try { 
                //判断添加还是修改
                if (sys.ID !=Guid.Empty)
                {
                    var data = db.SystemResourceModule.Find(sys.ID);
                    if (data != null)
                    {
                        data.ModuleCode = sys.ModuleCode;
                        data.ModuleName = sys.ModuleName;  
                        data.Url = sys.Url;                
                        data.Type = sys.Type;
                        db.Entry(data).State = System.Data.Entity.EntityState.Modified;
                    }
                }
                else
                {
                    sys.ID = Guid.Empty;
                    if (sys.ParentID == null || sys.ParentID == Guid.Empty)
                    {
                        sys.ParentID = Guid.Empty;
                    }
                    db.SystemResourceModule.Add(sys);
                }
                if (db.SaveChanges() > 0)
                {
                    listdata.code = 0;
                    listdata.msg = "提交成功";
                }
                else
                {
                    listdata.code = 1;
                    listdata.msg = "添加失败";
                }
            }
            catch (Exception ex)
            {
                listdata.code = 1;
                listdata.msg = "添加失败" + ex.Message;
            }


            return Json(listdata, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetInfo(Guid? id)
        {
            if (id == Guid.Empty || id == null)
            {
                JsonData.code = 1;
                JsonData.msg = "未接收到参数";
            }
            else
            {
                var entity = db.SystemResourceModule.Find(id);
                if (entity != null)
                {
                    JsonData.data = entity;
                }
                else
                {
                    JsonData.code = 1;
                    JsonData.msg = "未找到数据";
                }
            }
            return Json(JsonData, JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <returns></returns>
        public ActionResult Delete(Guid? ID)
        {

            var model = db.SystemResourceModule.Find(ID);
            //真删除
            db.SystemResourceModule.Remove(model);

            if (db.SaveChanges() > 0)
            {
                listdata.code = 0;
                listdata.msg = "删除成功";
            }
            else
            {
                listdata.code = 1;
                listdata.msg = "删除失败";
            }

            return Json(listdata, JsonRequestBehavior.AllowGet);
        }
    }
}