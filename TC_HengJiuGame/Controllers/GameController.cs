using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TC_HengJiuGame.Models;

namespace TC_HengJiuGame.Controllers
{
    public class GameController : Controller
    {
        HengJiuGameEntities db = new HengJiuGameEntities();

        ReturnJsonListData listdata = new ReturnJsonListData();
        ReturnJsonData ReturnData = new ReturnJsonData();
        // GET: Game
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Play()
        {
            return View();
        }
        //游戏角色查询
        public ActionResult GameList(int page, int limit, int? code, string name)
        {
            var list = db.GameRole.ToList();

            //查询条件
            if (!string.IsNullOrEmpty(name))
            {
                list = list.Where(a => a.RoleName.Contains(name)).ToList(); // 原逻辑正确，保留
            }
            
            if (code.HasValue)
            {
                list = list.Where(a => a.GameID == code).ToList();
            }
            //分页
            var offset = (page - 1) * limit;
            var newlist = list.OrderByDescending(a => a.ShelfTime).Skip(offset).Take(limit).ToList();

            listdata.code = 0;
            listdata.msg = "";
            listdata.count = list.Count;
            listdata.data = newlist;
            return Json(listdata, JsonRequestBehavior.AllowGet);
        }
        //游戏角色删除
        public ActionResult UserDelete(int? ID)
        {
            var model = db.GameRole.Find(ID);
            //真删除
            db.GameRole.Remove(model);
            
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
        //游戏角色添加和修改
        public ActionResult UsersSave(GameRole t)
        {
            try
            {
                //判断是添加还是修改
                if (t.ID != 0)
                {
                    var data = db.GameRole.Find(t.ID);

                    data.GameID = t.GameID;
                    data.RoleName = t.RoleName;
                    data.Sex = t.Sex;
                    data.ShelfTime = t.ShelfTime;
                    data.Lines = t.Lines;
                    data.RoleType = t.RoleType;
                    

                    db.Entry(data).State = System.Data.Entity.EntityState.Modified;

                }
                else
                {
                    db.GameRole.Add(t);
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



        //玩家角色查询
        public ActionResult PlayList(int page, int limit, string code, string name)
        {
            var list = db.V_Player.ToList();

            //查询条件
            if (!string.IsNullOrEmpty(name))
            {
                list = list.Where(a => a.Name.Contains(name)).ToList(); // 原逻辑正确，保留
            }

            if (!string.IsNullOrEmpty(code))
            {
                list = list.Where(a => a.GameName.Contains(code)).ToList();
            }
            //分页
            var offset = (page - 1) * limit;
            var newlist = list.OrderByDescending(a => a.RegisterTime).Skip(offset).Take(limit).ToList();

            listdata.code = 0;
            listdata.msg = "";
            listdata.count = list.Count;
            listdata.data = newlist;
            return Json(listdata, JsonRequestBehavior.AllowGet);
        }
        //玩家角色删除
        public ActionResult PlayDelete(int? ID)
        {
            var model = db.V_Player.Find(ID);
            //真删除
            db.V_Player.Remove(model);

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
        //玩家角色添加和修改
        /*public ActionResult PlaySave(V_Player t)
        {
            try
            {
                //判断是添加还是修改
                if (t.ID != 0)
                {
                    var data = db.V_Player.Find(t.ID);

                    data.Name = t.Name;
                    data.GameName = t.GameName;
                    data.GameArea = t.GameArea;
                    data.VIPLeve = t.VIPLeve;
                    data.PeakIntegral = t.PeakIntegral;
                    data.CurrentLeve = t.CurrentLeve;
                    data.HistoryLeve = t.HistoryLeve;
                    data.LastLoginTime = DateTime.Now;
                    data.RegisterTime = DateTime.Now;

                    db.Entry(data).State = System.Data.Entity.EntityState.Modified;

                }
                else
                {
                    db.V_Player.Add(t);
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
        }*/

        /*public ActionResult PlaySave(V_Player t)
        {
            try
            {
                if (t.ID != 0) // ===== 修改 =====
                {
                    // 根据视图里的 ID 找到 PlayerGame 表中的数据
                    var playerGame = db.PlayerGame.Find(t.ID);
                    if (playerGame != null)
                    {
                        // 更新 PlayerGame（玩家与游戏的关系数据）
                        playerGame.VIPLeve = t.VIPLeve;           // VIP 等级
                        playerGame.PeakIntegral = t.PeakIntegral; // 当前积分
                        playerGame.CurrentLeve = t.CurrentLeve;   // 当前段位
                        playerGame.HistoryLeve = t.HistoryLeve;   // 历史最高段位
                        playerGame.LastLoginTime = DateTime.Now;  // 最近登录时间

                        // 找到 PlayerInfo（玩家基本信息表）
                        var playerInfo = db.PlayerInfo.Find(playerGame.PlayerID);
                        if (playerInfo != null)
                        {
                            playerInfo.Name = t.Name; // 修改玩家名称
                        }

                        // 找到 Game（游戏表）
                        var game = db.Game.Find(playerGame.GameID);
                        if (game != null)
                        {
                            game.GameName = t.GameName; // 修改游戏名称
                            game.GameArea = t.GameArea; // 修改游戏渠道
                        }
                    }
                }
                else // ===== 新增 =====
                {
                    // 1. 新增玩家信息到 PlayerInfo
                    var playerInfo = new PlayerInfo
                    {
                        Name = t.Name  // 玩家名称
                    };
                    db.PlayerInfo.Add(playerInfo);
                    db.SaveChanges(); // 保存后才能拿到 playerInfo.ID

                    // 2. 查找 Game 是否已存在（根据 GameName 判断）
                    var game = db.Game.FirstOrDefault(x => x.GameName == t.GameName);
                    if (game == null)
                    {
                        // 如果不存在，则新增一条 Game
                        game = new Game
                        {
                            GameName = t.GameName, // 游戏名称
                            GameArea = t.GameArea  // 渠道
                        };
                        db.Game.Add(game);
                        db.SaveChanges(); // 保存后才能拿到 game.ID
                    }

                    // 3. 新增玩家与游戏的关联数据到 PlayerGame
                    var playerGame = new PlayerGame
                    {
                        PlayerID = playerInfo.ID,   // 外键：玩家 ID
                        GameID = game.ID,           // 外键：游戏 ID
                        VIPLeve = t.VIPLeve,        // VIP 等级
                        PeakIntegral = t.PeakIntegral, // 当前积分
                        CurrentLeve = t.CurrentLeve,   // 当前段位
                        HistoryLeve = t.HistoryLeve,   // 历史最高段位
                        RegisterTime = DateTime.Now,   // 注册时间
                        LastLoginTime = DateTime.Now   // 最近登录时间
                    };
                    db.PlayerGame.Add(playerGame);
                }

                // ===== 保存到数据库 =====
                if (db.SaveChanges() > 0)
                {
                    ReturnData.code = 0;
                    ReturnData.msg = "提交成功";
                }
                else
                {
                    ReturnData.code = 1;
                    ReturnData.msg = "提交失败";
                }
            }
            catch (Exception ex)
            {
                ReturnData.code = 1;
                ReturnData.msg = "操作失败：" + ex.Message;
            }

            return Json(ReturnData, JsonRequestBehavior.AllowGet);
        }*/

        public ActionResult PlaySave(V_Player t)
        {
            try
            {
                // ===================== 修改逻辑 =====================
                if (t.ID != 0)
                {
                    // Step 1: 找到 PlayerGame（玩家与游戏的关联数据）
                    // 为什么先查 PlayerGame？因为 V_Player 的 ID 实际上对应的是 PlayerGame.ID
                    var playerGame = db.PlayerGame.Find(t.ID);
                    if (playerGame != null)
                    {
                        // 修改 PlayerGame 里的数据（属于玩家和游戏之间的关系）
                        playerGame.VIPLeve = t.VIPLeve;           // 更新 VIP 等级
                        playerGame.PeakIntegral = t.PeakIntegral; // 更新当前积分
                        playerGame.CurrentLeve = t.CurrentLeve;   // 更新当前段位
                        playerGame.HistoryLeve = t.HistoryLeve;   // 更新历史最高段位
                        playerGame.LastLoginTime = DateTime.Now;  // 更新最后登录时间

                        // Step 2: 修改 PlayerInfo（玩家基本信息表）
                        // 为什么要单独修改？因为玩家名称是单独存放在 PlayerInfo 里的
                        var playerInfo = db.PlayerInfo.Find(playerGame.PlayerID);
                        if (playerInfo != null)
                        {
                            playerInfo.Name = t.Name; // 修改玩家名称
                        }

                        // Step 3: 修改 Game（游戏表）
                        // 为什么要修改？因为游戏名称、渠道存放在 Game 表里
                        var game = db.Game.Find(playerGame.GameID);
                        if (game != null)
                        {
                            game.GameName = t.GameName; // 更新游戏名称
                            game.GameArea = t.GameArea; // 更新渠道
                        }
                    }
                }
                // ===================== 新增逻辑 =====================
                else
                {
                    // Step 1: 新增 PlayerInfo（玩家基本信息）
                    // 为什么要先加 PlayerInfo？因为 PlayerGame 需要引用 PlayerInfo.ID
                    var playerInfo = new PlayerInfo
                    {
                        Name = t.Name  // 存玩家名称
                    };
                    db.PlayerInfo.Add(playerInfo);
                    db.SaveChanges(); // 保存后才能拿到 PlayerInfo.ID

                    // Step 2: 查找或新增 Game（游戏表）
                    // 为什么要先查？避免同一个游戏重复插入
                    var game = db.Game.FirstOrDefault(x => x.GameName == t.GameName);
                    if (game == null)
                    {
                        // 如果不存在，则新增游戏
                        game = new Game
                        {
                            GameName = t.GameName,
                            GameArea = t.GameArea
                        };
                        db.Game.Add(game);
                        db.SaveChanges(); // 保存后才能拿到 Game.ID
                    }

                    // Step 3: 新增 PlayerGame（玩家与游戏关系表）
                    // 为什么要最后加？因为它需要 PlayerInfo.ID 和 Game.ID 两个外键
                    var playerGame = new PlayerGame
                    {
                        PlayerID = playerInfo.ID,   // 外键：指向 PlayerInfo
                        GameID = game.ID,           // 外键：指向 Game
                        VIPLeve = t.VIPLeve,
                        PeakIntegral = t.PeakIntegral,
                        CurrentLeve = t.CurrentLeve,
                        HistoryLeve = t.HistoryLeve,
                        RegisterTime = DateTime.Now,  // 新注册时间
                        LastLoginTime = DateTime.Now  // 初始登录时间
                    };
                    db.PlayerGame.Add(playerGame);
                }

                // ===================== 最终保存 =====================
                if (db.SaveChanges() > 0)
                {
                    ReturnData.code = 0;
                    ReturnData.msg = "提交成功";
                }
                else
                {
                    ReturnData.code = 1;
                    ReturnData.msg = "提交失败";
                }
            }
            catch (Exception ex)
            {
                ReturnData.code = 1;
                ReturnData.msg = "操作失败：" + ex.Message;
            }

            return Json(ReturnData, JsonRequestBehavior.AllowGet);
        }



    }
}