using Hidistro.Entities.Members;
using Hidistro.SaleSystem.Members;
using Hidistro.UI.Web.ashxBase;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Hidistro.Entities.NewTwoDev;
using Hidistro.Core.Enums;
using Hidistro.SqlDal.Promotions;
using Hidistro.SaleSystem.NewTwoDev;
using Hidistro.Entities.NewPage;
using System.Data;
using Hidistro.SqlDal.NewPage;
using Hidistro.Core;
using Hidistro.Entities.Commodities;
using Hidistro.Core.Entities;

namespace Hidistro.UI.Web.Admin.NewPage.ashx
{
	public class RogsDough : AdminBaseHandler
	{
		public override void OnLoad(HttpContext context)
		{
			base.OnLoad(context);
			if (!string.IsNullOrWhiteSpace(base.action))
			{
				base.action = base.action.ToLower();
			}
            switch (base.action)
            {
                case "getlist"://获取团购列表
                    this.GetList(context);
                    break;
                case "getclearlist"://获取动态核算
                    this.GetClearList(context);
                    break; 
                case "gethubeilist"://2024/12/23 湖北活动
                    this.GetGetHubeiDay(context);
                    break;
                case "getfflist"://获取正常奖金发放
                    this.GetRogs_Dmoney_CountList(context);
                    break;
                case "getjtfflist"://获取锁定奖金发放
                    this.GetRogs_Smoney_CountList(context);
                    break;
                case "getmemberlist"://获取会员列表
                    this.GetMemberList(context);
                    break;
                case "delete"://删除团购信息
                    this.Delete(context);
                    break;
                case "deletearea"://删除区域
                    this.DeleteArea(context);
                    break;
                case "liquidation"://清算
                    this.Liquidation(context);
                    break;
                case "isdefault"://是否默认
                    this.IsDefault(context);
                    break;
                case "jjff"://奖金动态发放
                    this.jjff(context);
                    break;
                case "jtjjff"://奖金静态发放
                    this.jtjjff(context);
                    break;
                case "setoutmembers"://设置黑名单
                    this.SetOutMembers(context);
                    break;
                case "getarealist"://获取区域列表
                    this.GetAreaList(context);//获取区域列表
                    break;
                case "exec_cp_rogs_smoney_check"://静态核定
                    this.exec_cp_Rogs_Smoney_Check(context);
                    break;
                case "sysloglist":
                    this.GetSysLogList(context);
                    break;
                default:
                    throw new HidistroAshxException("错误的参数");
            }
		}

        /// 奖金动态发放

        private void jjff(HttpContext context)
        {
            NewPageDao dao = new NewPageDao();
            bool bln = dao.FFData();
            if (bln)
            {
                base.ReturnSuccessResult(context, "奖金发放成功！", 0, true);
                return;
            }
            throw new HidistroAshxException("奖金发放失败！");
        }

        /// 锁定用户奖金发放
        private void jtjjff(HttpContext context)
        {
            NewPageDao dao = new NewPageDao();
            int value = base.GetIntParam(context, "AutoID", false).Value;
            bool bln = dao.Exec_cp_Rogs_Smoney_Clear(value);
            if (bln)
            {
                base.ReturnSuccessResult(context, "奖金发放成功！", 0, true);
                return;
            }
            throw new HidistroAshxException("奖金发放失败！");
        }
        /// 获取团购列表数据
        private void GetList(HttpContext context)
		{
            DataGridViewModel<Dictionary<string, object>> listSplittinDraws = this.GetListSplittinDraws(context);
            string s = base.SerializeObjectToJson(listSplittinDraws);
            context.Response.Write(s);
            context.Response.End();
        }
        /// <summary>
        /// 获取动态核算列表数据
        private void GetClearList(HttpContext context)
        {
            DataGridViewModel<Dictionary<string, object>> listSplittinDraws = this.GetClearListSplittinDraws(context);
            string s = base.SerializeObjectToJson(listSplittinDraws);
            context.Response.Write(s);
            context.Response.End();
        }
        /// 2024/12/23湖北活动列表
        public class Draw
        {

            public string CreateDate { get; set; }  // 原始日期字符串

        }
        private void GetGetHubeiDay(HttpContext context)
        {
            DataGridViewModel<Dictionary<string, object>> listSplittinDraws = this.GetGetHubeiDaySplittinDraws(context);
            string s = base.SerializeObjectToJson(listSplittinDraws);
            context.Response.Write(s);
            context.Response.End();
        }
        /// <summary>
        /// 获取动态发放列表数据
        /// </summary>
        /// <param name="context"></param>
        private void GetRogs_Dmoney_CountList(HttpContext context)
        {
            DataGridViewModel<Dictionary<string, object>> listSplittinDraws = this.GetRogs_Dmoney_CountListSplittinDraws(context);
            string s = base.SerializeObjectToJson(listSplittinDraws);
            context.Response.Write(s);
            context.Response.End();
            //DataGridViewModel<Rogs_Dmoney_Count> listSplittinDraws = this.GetRogs_Dmoney_CountListSplittinDraws();
            //string s = base.SerializeObjectToJson(listSplittinDraws);
            //context.Response.Write(s);
            //context.Response.End();
        }
        /// <summary>
        /// 获取静态发放列表数据
        /// </summary>
        /// <param name="context"></param>
        private void GetRogs_Smoney_CountList(HttpContext context)
        {
            DataGridViewModel<Dictionary<string, object>> listSplittinDraws = this.GetRogs_Smoney_CountListSplittinDraws(context);
            string s = base.SerializeObjectToJson(listSplittinDraws);
            context.Response.Write(s);
            context.Response.End();
            //DataGridViewModel<Rogs_Smoney_Count> listSplittinDraws = this.GetRogs_Smoney_CountListSplittinDraws();
            //string s = base.SerializeObjectToJson(listSplittinDraws);
            //context.Response.Write(s);
            //context.Response.End();
        }
        /// <summary>
        /// 获取区域列表数据
        /// </summary>
        /// <param name="context"></param>
        private void GetAreaList(HttpContext context)
        {
            DataGridViewModel<Dictionary<string, object>> listSplittinDraws = this.GetAreaListSplittinDraws(context);
            string s = base.SerializeObjectToJson(listSplittinDraws);
            context.Response.Write(s);
            context.Response.End();
        }
        /// <summary>
        /// 获取系统日志列表数据
        /// </summary>
        /// <param name="context"></param>
        private void GetSysLogList(HttpContext context)
        {
            DataGridViewModel<Dictionary<string, object>> listSplittinDraws = this.GetSysLogListSplittinDraws(context);
            string s = base.SerializeObjectToJson(listSplittinDraws);
            context.Response.Write(s);
            context.Response.End();
        }
        /// <summary>
        /// 获取会员列表数据
        /// </summary>
        /// <param name="context"></param>
        private void GetMemberList(HttpContext context)
        {
            int value = base.GetIntParam(context, "AutoID", false).Value;
            DataGridViewModel<aspnet_Members> listSplittinDraws = this.Getaspnet_MembersListSplittinDraws(value);
            string s = base.SerializeObjectToJson(listSplittinDraws);
            context.Response.Write(s);
            context.Response.End();
        }
        /// <summary>
        /// 拼团
        /// </summary>
        /// <returns></returns>
        private DataGridViewModel<Dictionary<string, object>> GetListSplittinDraws(HttpContext context)
		{
            NewPageDao dao = new NewPageDao();
            DataGridViewModel<Dictionary<string, object>> dataGridViewModel = new DataGridViewModel<Dictionary<string, object>>();
            ProductQuery productQuery = new ProductQuery();
            int num = 1;
            int num2 = 10;
            num = context.Request["page"].ToInt(0);
            if (num < 1)
            {
                num = 1;
            }
            num2 = context.Request["rows"].ToInt(0);
            if (num2 < 1)
            {
                num2 = 10;
            }
            productQuery.PageSize = num2;
            productQuery.PageIndex = num;
            productQuery.SortOrder = SortAction.Desc;
            productQuery.SortBy = "Fperiod";
            productQuery.StoreId = 0;
            productQuery.IsFilterStoreProducts = true;
            productQuery.SupplierId = 0;

            DbQueryResult homeProducts = dao.GetRogs_DoughList(productQuery, "");
            dataGridViewModel.rows = DataHelper.DataTableToDictionary(homeProducts.Data);
            dataGridViewModel.total = homeProducts.TotalRecords;

            return dataGridViewModel;
        }
        /// <summary>
        ///  动态奖金 核定页
        private DataGridViewModel<Dictionary<string, object>> GetClearListSplittinDraws(HttpContext context)
        {
            NewPageDao dao = new NewPageDao();
            DataGridViewModel<Dictionary<string, object>> dataGridViewModel = new DataGridViewModel<Dictionary<string, object>>();
            ProductQuery productQuery = new ProductQuery();
            int num = 1;
            int num2 = 10;
            num = context.Request["page"].ToInt(0);
            if (num < 1)
            {
                num = 1;
            }
            num2 = context.Request["rows"].ToInt(0);
            if (num2 < 1)
            {
                num2 = 10;
            }
            productQuery.PageSize = num2;
            productQuery.PageIndex = num;
            productQuery.SortOrder = SortAction.Desc;
            productQuery.SortBy = "Fperiod";
            productQuery.StoreId = 0;
            productQuery.IsFilterStoreProducts = true;
            productQuery.SupplierId = 0;
            DbQueryResult homeProducts = dao.GetRogs_DoughList(productQuery, "Fclear=0");
            dataGridViewModel.rows = DataHelper.DataTableToDictionary(homeProducts.Data);
            dataGridViewModel.total = homeProducts.TotalRecords;
            return dataGridViewModel;
        }
        ///  2024/12/23 湖北活动列表
        private DataGridViewModel<Dictionary<string, object>> GetGetHubeiDaySplittinDraws(HttpContext context)
        {
            NewPageDao dao = new NewPageDao();
            DataGridViewModel<Dictionary<string, object>> dataGridViewModel = new DataGridViewModel<Dictionary<string, object>>();
            ProductQuery productQuery = new ProductQuery();
            int num = 1;
            int num2 = 10;
            num = context.Request["page"].ToInt(0);
            if (num < 1)
            {
                num = 1;
            }
            num2 = context.Request["rows"].ToInt(0);
            if (num2 < 1)
            {
                num2 = 10;
            }
            productQuery.PageSize = num2;
            productQuery.PageIndex = num;
            productQuery.SortOrder = SortAction.Desc;
            productQuery.SortBy = "Period";
            productQuery.StoreId = 0;
            productQuery.IsFilterStoreProducts = true;
            productQuery.SupplierId = 0;
            DbQueryResult homeProducts = dao.GetRogs_HubeiDay(productQuery, "0=0");
            dataGridViewModel.rows = DataHelper.DataTableToDictionary(homeProducts.Data);
            dataGridViewModel.total = homeProducts.TotalRecords;
            return dataGridViewModel;
        }
        /// <summary>
        /// 系统日志
        /// </summary>
        /// <returns></returns>
        private DataGridViewModel<Dictionary<string, object>> GetSysLogListSplittinDraws(HttpContext context)
        {
            NewPageDao dao = new NewPageDao();
            DataGridViewModel<Dictionary<string, object>> dataGridViewModel = new DataGridViewModel<Dictionary<string, object>>();
            ProductQuery productQuery = new ProductQuery();
            int num = 1;
            int num2 = 10;
            num = context.Request["page"].ToInt(0);
            if (num < 1)
            {
                num = 1;
            }
            num2 = context.Request["rows"].ToInt(0);
            if (num2 < 1)
            {
                num2 = 10;
            }
            productQuery.PageSize = num2;
            productQuery.PageIndex = num;
            productQuery.SortOrder = SortAction.Desc;
            productQuery.SortBy = "Fdaytime";
            productQuery.StoreId = 0;
            productQuery.IsFilterStoreProducts = true;
            productQuery.SupplierId = 0;

            DbQueryResult homeProducts = dao.GetRogs_ErrorList(productQuery);
            dataGridViewModel.rows = DataHelper.DataTableToDictionary(homeProducts.Data);
            dataGridViewModel.total = homeProducts.TotalRecords;

            return dataGridViewModel;
            //NewPageDao dao = new NewPageDao();
            //DataGridViewModel<Rogs_Dmoney_Count> dataGridViewModel = new DataGridViewModel<Rogs_Dmoney_Count>();
            //List<Rogs_Dmoney_Count> list = dao.GetRogs_Dmoney_CountList();
            //dataGridViewModel.rows = list;
            //dataGridViewModel.total = list.Count;
            //return dataGridViewModel;
        }
        /// <summary>
        /// 动态发放
        /// </summary>
        /// <returns></returns>
        private DataGridViewModel<Dictionary<string, object>> GetRogs_Dmoney_CountListSplittinDraws(HttpContext context)
        {
            NewPageDao dao = new NewPageDao();
            DataGridViewModel<Dictionary<string, object>> dataGridViewModel = new DataGridViewModel<Dictionary<string, object>>();
            ProductQuery productQuery = new ProductQuery();
            int num = 1;
            int num2 = 10;
            num = context.Request["page"].ToInt(0);
            if (num < 1)
            {
                num = 1;
            }
            num2 = context.Request["rows"].ToInt(0);
            if (num2 < 1)
            {
                num2 = 10;
            }
            productQuery.PageSize = num2;
            productQuery.PageIndex = num;
            productQuery.SortOrder = SortAction.Desc;
            productQuery.SortBy = "Fdaytime";
            productQuery.StoreId = 0;
            productQuery.IsFilterStoreProducts = true;
            productQuery.SupplierId = 0;

            DbQueryResult homeProducts = dao.GetRogs_Dmoney_CountList(productQuery);
            dataGridViewModel.rows = DataHelper.DataTableToDictionary(homeProducts.Data);
            dataGridViewModel.total = homeProducts.TotalRecords;

            return dataGridViewModel;
            //NewPageDao dao = new NewPageDao();
            //DataGridViewModel<Rogs_Dmoney_Count> dataGridViewModel = new DataGridViewModel<Rogs_Dmoney_Count>();
            //List<Rogs_Dmoney_Count> list = dao.GetRogs_Dmoney_CountList();
            //dataGridViewModel.rows = list;
            //dataGridViewModel.total = list.Count;
            //return dataGridViewModel;
        }
        /// <summary>
        /// 静态发放
        /// </summary>
        /// <returns></returns>
        private DataGridViewModel<Dictionary<string, object>> GetRogs_Smoney_CountListSplittinDraws(HttpContext context)
        {
            NewPageDao dao = new NewPageDao();
            DataGridViewModel<Dictionary<string, object>> dataGridViewModel = new DataGridViewModel<Dictionary<string, object>>();
            ProductQuery productQuery = new ProductQuery();
            int num = 1;
            int num2 = 10;
            num = context.Request["page"].ToInt(0);
            if (num < 1)
            {
                num = 1;
            }
            num2 = context.Request["rows"].ToInt(0);
            if (num2 < 1)
            {
                num2 = 10;
            }
            productQuery.PageSize = num2;
            productQuery.PageIndex = num;
            productQuery.SortOrder = SortAction.Desc;
            productQuery.SortBy = "Fdaytime";
            productQuery.StoreId = 0;
            productQuery.IsFilterStoreProducts = true;
            productQuery.SupplierId = 0;

            DbQueryResult homeProducts = dao.GetRogs_Smoney_CountList(productQuery);
            dataGridViewModel.rows = DataHelper.DataTableToDictionary(homeProducts.Data);
            dataGridViewModel.total = homeProducts.TotalRecords;

            return dataGridViewModel;
            //NewPageDao dao = new NewPageDao();
            //DataGridViewModel<Rogs_Smoney_Count> dataGridViewModel = new DataGridViewModel<Rogs_Smoney_Count>();
            //List<Rogs_Smoney_Count> list = dao.GetRogs_Smoney_CountList();
            //dataGridViewModel.rows = list;
            //dataGridViewModel.total = list.Count;
            //return dataGridViewModel;
        }
        /// <summary>
        /// 会员
        /// </summary>
        /// <returns></returns>
        private DataGridViewModel<aspnet_Members> Getaspnet_MembersListSplittinDraws(int value)
        {
            NewPageDao dao = new NewPageDao();
            DataGridViewModel<aspnet_Members> dataGridViewModel = new DataGridViewModel<aspnet_Members>();
            List<aspnet_Members> list = dao.Getaspnet_MembersList(value);
            dataGridViewModel.rows = list;
            dataGridViewModel.total = list.Count;
            return dataGridViewModel;
        }
        /// <summary>
        /// 区域
        /// </summary>
        /// <returns></returns>
        private DataGridViewModel<Dictionary<string, object>> GetAreaListSplittinDraws(HttpContext context)
        {
            NewPageDao dao = new NewPageDao();
            DataGridViewModel<Dictionary<string, object>> dataGridViewModel = new DataGridViewModel<Dictionary<string, object>>();
            ProductQuery productQuery = new ProductQuery();
            int num = 1;
            int num2 = 10;
            num = context.Request["page"].ToInt(0);
            if (num < 1)
            {
                num = 1;
            }
            num2 = context.Request["rows"].ToInt(0);
            if (num2 < 1)
            {
                num2 = 10;
            }
            productQuery.PageSize = num2;
            productQuery.PageIndex = num;
            productQuery.SortOrder = SortAction.Asc;
            productQuery.SortBy = "autoid";
            productQuery.StoreId = 0;
            productQuery.IsFilterStoreProducts = true;
            productQuery.SupplierId = 0;
            ///////////////
            DbQueryResult homeProducts = dao.GetRogs_Dough_AreaList(productQuery);
            dataGridViewModel.rows = DataHelper.DataTableToDictionary(homeProducts.Data);
            dataGridViewModel.total = homeProducts.TotalRecords;
            //////////////////////

            return dataGridViewModel;
            //DataGridViewModel<Rogs_Dough_Area> dataGridViewModel = new DataGridViewModel<Rogs_Dough_Area>();
            //List<Rogs_Dough_Area> list = GetRogs_Dough_AreahAllList();
            //DataTable dt = BizProjcess.GetAreaList();
            //foreach (var item in list)
            //{
            //    item.Ftime = System.DateTime.Parse(item.Ftime).ToString("yyyy-MM-dd HH:mm:ss");
            //    DataRow[] dr = dt.Select(" AutoID=" + item.AutoID + "");
            //    if (dr.Length > 0)
            //    {
            //        item.FareaName = dr[0]["Farea"].ToString();
            //    }
            //    switch (item.Fdisplay)
            //    {
            //        case 0:
            //            item.FdisplayName = "不显示";
            //            break;
            //        case 1:
            //            item.FdisplayName = "显示";
            //            break;
            //    }
            //}
            //dataGridViewModel.rows = list;
            //dataGridViewModel.total = list.Count;
            //return dataGridViewModel;
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="context"></param>
        private void Delete(HttpContext context)
		{
			int value = base.GetIntParam(context, "AutoID", false).Value;
            DataTable dt = BizProjcess.GetRogsMemberAccountByGroupID(value);
            if (dt.Rows.Count > 0)
            {
                throw new HidistroAshxException("活动已有会员购买,不能删除！");
            }

            if (BizProjcess.DeleteRogsDough(value))
			{
				base.ReturnSuccessResult(context, "已经成功删除选择的活动！", 0, true);
				return;
			}
			throw new HidistroAshxException("删除失败！");
		}
        /// <summary>
        /// 删除区域
        /// </summary>
        /// <param name="context"></param>
        private void DeleteArea(HttpContext context)
        {
            int value = base.GetIntParam(context, "AutoID", false).Value;
            NewPageDao dao = new NewPageDao();
            bool bln = dao.AreaIsUse(value);
            if (bln)
            {
                throw new HidistroAshxException("区域已被引用,不能删除！");
            }

            if (dao.DelRogs_Dough_Area(value))
            {
                base.ReturnSuccessResult(context, "已经成功删除选择的区域！", 0, true);
                return;
            }
            throw new HidistroAshxException("删除失败！");
        }
        /// <summary>
        /// 清算
        /// </summary>
        /// <param name="context"></param>
        private void Liquidation(HttpContext context)
        {
            int AutoID = base.GetIntParam(context, "AutoID", false).Value;
            int Period = base.GetIntParam(context, "Period", false).Value;
            if (MemberHelper.DeleteMemberGrade(AutoID))
            {
                base.ReturnSuccessResult(context, "已经成功删除选择的会员等级！", 0, true);
                return;
            }
            throw new HidistroAshxException("不能删除默认的会员等级或有会员的等级！");
        }
        private void IsDefault(HttpContext context)
		{
			int value = base.GetIntParam(context, "GradeId", false).Value;
			MemberGradeInfo memberGrade = MemberHelper.GetMemberGrade(value);
			if (!memberGrade.IsDefault)
			{
				MemberHelper.SetDefalutMemberGrade(value);
				base.ReturnSuccessResult(context, "", 0, true);
			}
		}
        private List<Rogs_Dough> GetRogsDoughAllList()
        {
            List<Rogs_Dough> list = new List<Rogs_Dough>(new CountDownDao().Gets<Rogs_Dough>("Fperiod,farea", SortAction.Desc, null));
            return list;
        }
        private List<Rogs_Dough_Area> GetRogs_Dough_AreahAllList()
        {
            List<Rogs_Dough_Area> list = new List<Rogs_Dough_Area>(new CountDownDao().Gets<Rogs_Dough_Area>("AutoID", SortAction.Asc, null));
            return list;
        }
        /// <summary>
        /// 设置黑名单
        /// </summary>
        /// <param name="context"></param>
        private void SetOutMembers(HttpContext context)
        {
            NewPageDao dao = new NewPageDao();
            int MainID = base.GetIntParam(context, "MainID", false).Value;
            string UserIDS = base.GetParameter(context, "UserIDS", false);
            if (dao.SetOutMembers(MainID,UserIDS))
            {
                base.ReturnSuccessResult(context, "设置成功！", 0, true);
                return;
            }
            throw new HidistroAshxException("设置失败！");
        }
        /// <summary>
        /// 静态核定
        /// </summary>
        private void exec_cp_Rogs_Smoney_Check(HttpContext context)
        {
            string date = base.GetParameter(context, "BookDate", false);
            
            NewPageDao dao = new NewPageDao();
            bool bln = dao.exec_cp_Rogs_Smoney_Check(date);
            if (bln)
            {
                base.ReturnSuccessResult(context, "执行成功！", 0, true);
                return;
            }
            throw new HidistroAshxException("执行失败！");
        }
    }
}
