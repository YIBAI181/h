using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers
{
    [LoginFitterController]
    public class OrgManageController : Controller
    {
        // GET: OrgManage
        /*TC_HengJiuGame_DBEntities db = new TC_HengJiuGame_DBEntities();*/
        HengJiuGameEntities db = new HengJiuGameEntities();
        ReturnJsonListData listdata = new ReturnJsonListData();
        ReturnJsonData JsonData = new ReturnJsonData();
        public ActionResult Index()
        {
            return View();
        }
        //查询
        public ActionResult GetList(int page, int limit, string name, string code)
        {
            var newTreeList = new List<TreeListData>();
            var list = db.OrganizationStructure.Where(a => a.ParentID == Guid.Empty).ToList();

            foreach (var item in list)
            {
                TreeListData treedata = new TreeListData();
                treedata.id = item.ID;
                treedata.name = item.OrgName;
                treedata.code = item.OrgCode;
                treedata.parentId = item.ParentID;
                treedata.leve = item.Leve;
                treedata.isParent = db.OrganizationStructure.Any(a => a.ParentID == item.ID);
                treedata.children = BindTree(list,item.ID);
                newTreeList.Add(treedata);
            }
            listdata.code = 0;
            listdata.count = newTreeList.Count;
            listdata.data = newTreeList;
            return Json(listdata, JsonRequestBehavior.AllowGet);
        }
        //递归
        public List<object> BindTree(List<OrganizationStructure> list,  Guid ID)
        {
            List<object> treeList = new List<object>();
            var chlildList = db.OrganizationStructure.Where(a => a.ParentID == ID).ToList();
            foreach (var item in chlildList)
            {
                TreeListData treedata = new TreeListData();
                treedata.id = item.ID;
                treedata.name = item.OrgName;
                treedata.code = item.OrgCode;
                treedata.parentId = item.ParentID;
                treedata.leve = item.Leve;
                treedata.isParent = db.OrganizationStructure.Any(a => a.ParentID == item.ID);
                treedata.children = BindTree(chlildList, item.ID);
                treeList.Add(treedata);
            }
            return treeList;
        }

        //返回树状格式的实体数据
        public class TreeListData
        {
            public Guid id { get; set; }
            public string name { get; set; }
            public string code { get; set; }
            public int? leve { get; set; }
            public Guid? parentId { get; set; }
            public IEnumerable<object> children { get; set; }
            public bool isParent { get; set; }
        }
        //删除
        public ActionResult Delete(Guid? ID)
        {
            
            var model = db.OrganizationStructure.Find(ID);
            //真删除
            db.OrganizationStructure.Remove(model);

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
        //子集添加和修改
        public ActionResult Save(OrganizationStructure org)
        {
            try
            {
                //判断是添加还是修改
                if (org.ID != Guid.Empty)
                {

                    var data = db.OrganizationStructure.Find(org.ID);
                    if (data != null)
                    {
                        data.OrgName = org.OrgName;
                        data.OrgCode = org.OrgCode;
                        db.Entry(data).State = System.Data.Entity.EntityState.Modified;
                        
                    }
                }
                else
                {
                    org.ID = Guid.NewGuid();

                    if (org.ParentID == null || org.ParentID == Guid.Empty)
                    {
                        org.ParentID = Guid.Empty; 
                    }
                    db.OrganizationStructure.Add(org);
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
            if (id == Guid.Empty || id == null )
            {
                JsonData.code = 1;
                JsonData.msg = "未接收到参数";
            }
            else
            {
                var entity = db.OrganizationStructure.Find(id);
                if (entity!=null)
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
        //顶级的添加
        public ActionResult Add(OrganizationStructure org)
        {
            try
            {
               
                org.ID = Guid.NewGuid();
                org.Leve = 0;
                org.ParentID = Guid.Empty;

                db.OrganizationStructure.Add(org);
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

    }
} 