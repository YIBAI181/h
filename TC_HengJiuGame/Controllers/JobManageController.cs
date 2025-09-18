using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers
{
    [LoginFitterController]
    public class JobManageController : Controller
    {
        HengJiuGameEntities db = new HengJiuGameEntities();

        ReturnJsonListData listdata = new ReturnJsonListData();
        ReturnJsonData ReturnData = new ReturnJsonData();
        public ActionResult Index()
        {
            return View();
        }
        //查询

        public ActionResult GetList(int page, int limit, string name, string code)
        {
            var list = db.Job.Where(a => a.IsDel == false).ToList();

            if (!string.IsNullOrEmpty(name))
            {
                list = db.Job.Where(a => a.JobName.Contains(name)).ToList();
            }

            if (!string.IsNullOrEmpty(code))
            {
                list = db.Job.Where(a => a.JobName.Contains(code)).ToList();
            }

            var offset = (page - 1) * limit;
            var newlist = list.OrderByDescending(a => a.CreateDate).Skip(offset).Take(limit).ToList();

            listdata.code = 0;
            listdata.msg = "";
            listdata.count = list.Count;
            listdata.data = newlist;
            return Json(listdata, JsonRequestBehavior.AllowGet);
        }
        //添加和修改
        public ActionResult Save(Job job)
        {
            try
            {
                if (job.ID!=Guid.Empty)
                {
                    var data = db.Job.Find(job.ID);
                    
                    data.JobName = job.JobName;
                    data.JobCode = job.JobCode;
                     data.ModifyDate = DateTime.Now;

                    db.Entry(data).State = System.Data.Entity.EntityState.Modified;
                    
                }
                else
                {
                    job.ID = Guid.NewGuid();
                    job.ModifyDate = DateTime.Now;
                    job.CreateDate = DateTime.Now;
                    job.IsDel = false;

                    db.Job.Add(job);
                }
                
                if (db.SaveChanges() > 0)
                {
                    ReturnData.code = 0;
                    ReturnData.msg = "提交成功";
                }
                else
                {
                    ReturnData.code = 1;
                    ReturnData.msg = "添加失败";
                }
            }catch(Exception ex)
            {
                ReturnData.code = 1;
                ReturnData.msg = "添加失败"+ex.Message;
            }
            
            return Json(ReturnData,JsonRequestBehavior.AllowGet);
        }
        //删除
        public ActionResult Delete(Guid? ID)
        {
            var model = db.Job.Find(ID);
            //真删除
            db.Job.Remove(model);
            
            if (db.SaveChanges() > 0)
            {
                ReturnData.code = 0;
                ReturnData.msg = "删除成功";
            }
            else
            {
                ReturnData.code = 1;
                ReturnData.msg = "删除失败";
            }

            return Json(ReturnData, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Users()
        {
            return View();
        }
        //员工查询
        public ActionResult UsersList(int page, int limit, string code, string startTime, string endTime)
        {
            var list = db.Users.ToList();
            

            /*if (!string.IsNullOrEmpty(name))
            {
                list = db.T_Users.Where(a => a.UserName.Contains(name)).ToList();
            }*/

            if (!string.IsNullOrEmpty(code))
            {
                list = list.Where(a => a.UserCode.Contains(code)).ToList();
            }
            if (!string.IsNullOrEmpty(startTime) && !string.IsNullOrEmpty(endTime))
            {
                list = list.Where(a => a.CreateDate >= DateTime.Parse(startTime) && a.CreateDate <= DateTime.Parse(endTime)).ToList();

            }


            var offset = (page - 1) * limit;
            var newlist = list.OrderByDescending(a => a.CreateDate).Skip(offset).Take(limit).ToList();

            listdata.code = 0;
            listdata.msg = "";
            listdata.count = list.Count;
            listdata.data = newlist;
            return Json(listdata, JsonRequestBehavior.AllowGet);
        }
        //员工添加和修改
        public ActionResult UsersSave(Users t)
        {
            try
            {
                if (t.ID != Guid.Empty)
                {
                    var data = db.Users.Find(t.ID);

                    data.UserCode = t.UserCode;
                    data.UserName = t.UserName;
                    data.Sex = t.Sex;
                    data.BirthDay = t.BirthDay;
                    data.Status = t.Status;
                    data.Email = t.Email;
                    data.Tel = t.Tel;
                    data.Address = t.Address;
                    data.ModifyDate = DateTime.Now;

                    db.Entry(data).State = System.Data.Entity.EntityState.Modified;

                }
                else
                {
                    t.ID = Guid.NewGuid();
                    t.ModifyDate = DateTime.Now;
                    t.CreateDate = DateTime.Now;
                    t.Status = false;

                    db.Users.Add(t);
                }

                if (db.SaveChanges() > 0)
                {
                    ReturnData.code = 0;
                    ReturnData.msg = "提交成功";
                }
                else
                {
                    ReturnData.code = 1;
                    ReturnData.msg = "添加失败";
                }
            }
            catch (Exception ex)
            {
                ReturnData.code = 1;
                ReturnData.msg = "添加失败" + ex.Message;
            }

            return Json(ReturnData, JsonRequestBehavior.AllowGet);
        }
        //员工删除
        public ActionResult UserDelete(Guid? ID)
        {
            var model = db.Users.Find(ID);
            //真删除
            db.Users.Remove(model);
            //假删除
            //
            if (db.SaveChanges() > 0)
            {
                ReturnData.code = 0;
                ReturnData.msg = "提交成功";
            }
            else
            {
                ReturnData.code = 1;
                ReturnData.msg = "添加失败";
            }

            return Json(ReturnData, JsonRequestBehavior.AllowGet);
        }
        //批量删除
        public ActionResult DeleteAll(string selectedRows)
        {
            var idList = selectedRows.Split(',');
            var deleteData = db.Users.Where(a => idList.Contains(a.ID.ToString())).ToList();

            db.Users.RemoveRange(deleteData);

            if (db.SaveChanges() > 0)
            {
                ReturnData.code = 0;
                ReturnData.msg = "删除成功";
            }
            else
            {
                ReturnData.code = 1;
                ReturnData.msg = "删除失败";
            }

            return Json(ReturnData, JsonRequestBehavior.AllowGet);
        }
        //导出
        // 自定义FileResult，确保临时文件在响应完成后被删除
        public class TemporaryFileResult : FileResult
        {
            private readonly string _filePath;

            public TemporaryFileResult(string filePath, string contentType)
                : base(contentType)
            {
                _filePath = filePath;
            }

            protected override void WriteFile(HttpResponseBase response)
            {
                // 打开文件流并写入响应
                using (var fileStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
                {
                    var buffer = new byte[4096];
                    int bytesRead;
                    while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        response.OutputStream.Write(buffer, 0, bytesRead);
                    }
                }

                // 响应完成后删除临时文件
                response.Flush();
                response.End();
                if (System.IO.File.Exists(_filePath))
                {
                    System.IO.File.Delete(_filePath);
                }
            }
        }

        // 导出Excel方法（使用自定义TemporaryFileResult）
        public ActionResult ExportExcel(string code, string startTime, string endTime, string selectedIds)
        {
            try
            {
                // 1. 查询数据（逻辑不变）
                List<Users> userList = new List<Users>();
                if (!string.IsNullOrEmpty(selectedIds))
                {
                    var idArray = selectedIds.Split(',').Select(Guid.Parse).ToList();
                    userList = db.Users.Where(u => idArray.Contains(u.ID)).ToList();
                }
                else
                {
                    userList = db.Users.ToList();
                    if (!string.IsNullOrEmpty(code))
                        userList = userList.Where(u => u.UserCode.Contains(code)).ToList();
                    if (!string.IsNullOrEmpty(startTime) && !string.IsNullOrEmpty(endTime))
                    {
                        if (DateTime.TryParse(startTime, out DateTime start) && DateTime.TryParse(endTime, out DateTime end))
                            userList = userList.Where(u => u.CreateDate >= start && u.CreateDate <= end).ToList();
                    }
                }

                // 2. 创建临时文件（确保文件名唯一）
                string tempFileName = Guid.NewGuid().ToString() + ".xlsx";
                string tempFilePath = Path.Combine(Server.MapPath("~/App_Data/Temp"), tempFileName);

                // 确保临时文件夹存在
                Directory.CreateDirectory(Path.GetDirectoryName(tempFilePath));

                // 3. 生成Excel并写入临时文件
                using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
                {
                    IWorkbook workbook = new XSSFWorkbook();
                    ISheet sheet = workbook.CreateSheet("员工信息表");

                    // 设置表头（逻辑不变）
                    IRow headerRow = sheet.CreateRow(0);
                    string[] headers = { "员工账号", "员工名称", "性别", "出生日期", "年龄", "是否离职", "邮箱", "电话", "员工住址", "创建时间", "修改时间" };
                    ICellStyle headerStyle = workbook.CreateCellStyle();
                    IFont headerFont = workbook.CreateFont();
                    headerFont.Boldweight = short.MaxValue;
                    headerStyle.SetFont(headerFont);
                    headerStyle.Alignment = HorizontalAlignment.Center;

                    for (int i = 0; i < headers.Length; i++)
                    {
                        ICell cell = headerRow.CreateCell(i);
                        cell.SetCellValue(headers[i]);
                        cell.CellStyle = headerStyle;
                        sheet.AutoSizeColumn(i);
                    }

                    // 填充数据行（逻辑不变）
                    for (int rowIdx = 0; rowIdx < userList.Count; rowIdx++)
                    {
                        Users user = userList[rowIdx];
                        IRow dataRow = sheet.CreateRow(rowIdx + 1);

                        dataRow.CreateCell(0).SetCellValue(user.UserCode ?? "");
                        dataRow.CreateCell(1).SetCellValue(user.UserName ?? "");
                        dataRow.CreateCell(2).SetCellValue((bool)user.Sex ? "男" : "女");

                        if (user.BirthDay.HasValue)
                            dataRow.CreateCell(3).SetCellValue(user.BirthDay.Value.ToString("yyyy-MM-dd"));
                        else
                            dataRow.CreateCell(3).SetCellValue("");

                        int age = 0;
                        if (user.BirthDay.HasValue)
                        {
                            age = DateTime.Now.Year - user.BirthDay.Value.Year;
                            if (DateTime.Now.Month < user.BirthDay.Value.Month ||
                                (DateTime.Now.Month == user.BirthDay.Value.Month && DateTime.Now.Day < user.BirthDay.Value.Day))
                                age--;
                        }
                        dataRow.CreateCell(4).SetCellValue(age);

                        dataRow.CreateCell(5).SetCellValue((bool)user.Status ? "离职" : "在职");
                        dataRow.CreateCell(6).SetCellValue(user.Email ?? "");
                        dataRow.CreateCell(7).SetCellValue(user.Tel ?? "");
                        dataRow.CreateCell(8).SetCellValue(user.Address ?? "");
                        dataRow.CreateCell(9).SetCellValue(user.CreateDate.HasValue ? user.CreateDate.Value.ToString("yyyy-MM-dd") : "");
                        dataRow.CreateCell(10).SetCellValue(user.ModifyDate.HasValue ? user.ModifyDate.Value.ToString("yyyy-MM-dd") : "");
                    }

                    workbook.Write(fileStream);
                    workbook.Close();
                }

                // 4. 使用自定义FileResult返回文件并确保清理
                string fileName = HttpUtility.UrlEncode("员工信息表_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx", System.Text.Encoding.UTF8);
                return new TemporaryFileResult(tempFilePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                };
            }
            catch (Exception ex)
            {
                // 记录错误日志
                string logPath = Path.Combine(Server.MapPath("~/App_Data/Logs"), "export_errors.log");
                Directory.CreateDirectory(Path.GetDirectoryName(logPath));
                System.IO.File.AppendAllText(logPath, $"[{DateTime.Now}] 导出错误: {ex.ToString()}\r\n");

                return Content("导出失败：" + ex.Message);
            }
        }
        //上传视图
        public ActionResult Upload()
        {
            return View();
        }
        //上传功能
        [HttpPost]
        public ActionResult Upload(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength <= 0)
            {
                return Json(new { success = false, message = "未上传文件" });
            }

            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (fileExtension != ".xls" && fileExtension != ".xlsx")
            {
                return Json(new { success = false, message = "请上传Excel文件（.xls或.xlsx）" });
            }

            List<T_Users> userList = new List<T_Users>();
            List<UploadResult> uploadResults = new List<UploadResult>();

            try
            {
                IWorkbook workbook;
                using (var stream = file.InputStream)
                {
                    if (fileExtension == ".xls")
                        workbook = new HSSFWorkbook(stream);
                    else
                        workbook = new XSSFWorkbook(stream);
                }

                ISheet sheet = workbook.GetSheetAt(0);
                if (sheet == null)
                {
                    return Json(new { success = false, message = "Excel中没有找到工作表" });
                }

                // 检查表头
                IRow headerRow = sheet.GetRow(0);
                if (headerRow == null || headerRow.GetCell(1)?.ToString() != "员工账号")
                {
                    return Json(new { success = false, message = "Excel格式不正确，请使用正确的模板" });
                }

                for (int i = 2; i <= sheet.LastRowNum; i++)
                {
                    IRow row = null;
                    try
                    {
                        row = sheet.GetRow(i);
                        if (row == null) continue;

                        string userCode = row.GetCell(1)?.ToString();
                        if (string.IsNullOrWhiteSpace(userCode))
                        {
                            uploadResults.Add(new UploadResult
                            {
                                UserCode = "",
                                Success = false,
                                Desc = "员工账号不能为空"
                            });
                            continue;
                        }

                        DateTime? birthDay = null;
                        var birthDayCell = row.GetCell(4);
                        if (birthDayCell != null)
                        {
                            if (birthDayCell.CellType == CellType.Numeric)
                                birthDay = birthDayCell.DateCellValue;
                            else if (birthDayCell.CellType == CellType.String && DateTime.TryParse(birthDayCell.StringCellValue, out DateTime dt))
                                birthDay = dt;
                        }

                        var user = new T_Users
                        {
                            // ⚠️ 如果数据库ID是int自增，这里不要赋值
                            ID = Guid.NewGuid(),
                            PassWord = "123456",
                            UserCode = userCode,
                            UserName = row.GetCell(2)?.ToString(),
                            Sex = row.GetCell(3)?.ToString() =="男",
                            BirthDay = birthDay,
                            Email = row.GetCell(5)?.ToString(),
                            Tel = row.GetCell(6)?.ToString(),
                            Address = row.GetCell(8)?.ToString(),
                            CreateDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                            ModifyDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)

                        };

                        userList.Add(user);
                        uploadResults.Add(new UploadResult
                        {
                            UserCode = userCode,
                            Success = true,
                            Desc = "导入成功"
                        });
                    }
                    catch (Exception ex)
                    {
                        uploadResults.Add(new UploadResult
                        {
                            UserCode = row?.GetCell(1)?.ToString() ?? "",
                            Success = false,
                            Desc = ex.Message
                        });
                    }
                }

                // 保存到 Session
                string identification = "Upload" + LoginFitterController.t.UserCode;
                Session[identification] = userList;

                return Json(new
                {
                    success = true,
                    message = $"处理完成，共{sheet.LastRowNum}行，成功{userList.Count}行，失败{sheet.LastRowNum - userList.Count}行",
                    identification = identification,  // 返回给前端
                    data = uploadResults
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "解析Excel失败: " + ex.Message });
            }
        }
        // 新增上传结果类
        public class UploadResult
        {
            public string UserCode { get; set; }
            public bool Success { get; set; }
            public string Desc { get; set; }
        }

        public ActionResult SaveUpload(string identification)
        {
            if (string.IsNullOrEmpty(identification))
            {
                return Json(new { code = 1, msg = "标识符不明确" }, JsonRequestBehavior.AllowGet);
            }

            var userlist = Session[identification] as List<Users>;
            if (userlist == null || userlist.Count == 0)
            {
                return Json(new { code = 1, msg = "请重新上传数据" }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                db.Users.AddRange(userlist);
                int rows = db.SaveChanges();

                if (rows > 0)
                    return Json(new { code = 0, msg = "导入成功" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 1, msg = "导入失败" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 1, msg = "导入失败：" + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


    }
}