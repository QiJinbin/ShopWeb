using Hidistro.Core;
using Hidistro.Core.Entities;
using Hidistro.Core.Enums;
using Hidistro.Entities;
using Hidistro.Entities.Commodities;
using Hidistro.Entities.Depot;
using Hidistro.Entities.Orders;
using Hidistro.Entities.Promotions;
using Hidistro.Entities.Sales;
using Hidistro.SqlDal.Depot;
using Hidistro.SqlDal.Promotions;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using Hidistro.Entities.NewTwoDev;
using Hidistro.Entities.Members;
using Hidistro.Core.Helper;
using Hidistro.Entities.NewPage;

namespace Hidistro.SqlDal.NewPage
{
    public class NewPageDao : BaseDao
    {
        /// <summary>
        /// 清算数据
        /// </summary>
        /// <param name="autoid"></param>
        /// <param name="period"></param>
        /// <param name="plan"></param>
        /// <returns></returns>
        public bool LiquidationData(int autoid,int period,int plan)
        {
            DataSet dataSet = new DataSet();
            DbCommand storedProcCommand = base.database.GetStoredProcCommand("cp_Rogs_Hubeimoney_Check");
            base.database.AddInParameter(storedProcCommand, "Fperiod", DbType.Int32, period);
            base.database.AddInParameter(storedProcCommand, "MainID", DbType.Int32, autoid);
            base.database.AddInParameter(storedProcCommand, "Fplan", DbType.Int32, plan);
            base.database.ExecuteDataSet(storedProcCommand);
            return true;
        }
        /// <summary>
        /// 按条件获取区域信息
        /// </summary>
        /// <param name="strColName"></param>
        /// <param name="strVal"></param>
        /// <returns></returns>
        public DataTable GetAreaById(string strVal)
        {
            DataTable result = null;
            string sql = "select * from Rogs_Dough_Area where autoid=@Val";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(sql);
            base.database.AddInParameter(sqlStringCommand, "Val", DbType.String, strVal);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                result = DataHelper.ConverDataReaderToDataTable(reader);
            }
            return result;
        }
        /// <summary>
        /// 按条件获取区域信息
        /// </summary>
        /// <param name="strColName"></param>
        /// <param name="strVal"></param>
        /// <returns></returns>
        public DataTable GetAreaByName(string strVal,string strid)
        {
            DataTable result = null;
            string sql = "select * from Rogs_Dough_Area where farea=@Val";
            if(strid!=null)
            {
                sql += " and autoid<>@AutoID";
            }
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(sql);
            base.database.AddInParameter(sqlStringCommand, "Val", DbType.String, strVal);
            base.database.AddInParameter(sqlStringCommand, "AutoID", DbType.String, strid);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                result = DataHelper.ConverDataReaderToDataTable(reader);
            }
            return result;
        }
        /// <summary>
        /// 添加区域
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool AddRogs_Dough_Area(Rogs_Dough_Area entity)
        {
            string strSql = "insert into Rogs_Dough_Area (Farea,Ftime,Fdisplay)";
            strSql += " values ";
            strSql += "(@Farea,@Ftime,@Fdisplay)";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(strSql);
            base.database.AddInParameter(sqlStringCommand, "Farea", DbType.String, entity.Farea);
            base.database.AddInParameter(sqlStringCommand, "Ftime", DbType.String, entity.Ftime);
            base.database.AddInParameter(sqlStringCommand, "Fdisplay", DbType.Int32, entity.Fdisplay);
            int intRel = base.database.ExecuteNonQuery(sqlStringCommand);
            return intRel > 0 ? true : false;
        }
        /// <summary>
        /// 修改区域
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool EditRogs_Dough_Area(Rogs_Dough_Area entity)
        {
            string strSql = "update Rogs_Dough_Area set Farea=@Farea,Ftime=@Ftime,Fdisplay=@Fdisplay";
            strSql += " where AutoID=@AutoID";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(strSql);
            base.database.AddInParameter(sqlStringCommand, "Farea", DbType.String, entity.Farea);
            base.database.AddInParameter(sqlStringCommand, "Ftime", DbType.String, entity.Ftime);
            base.database.AddInParameter(sqlStringCommand, "Fdisplay", DbType.Int32, entity.Fdisplay);
            base.database.AddInParameter(sqlStringCommand, "AutoID", DbType.Int32, entity.AutoID);
            int intRel = base.database.ExecuteNonQuery(sqlStringCommand);
            return intRel > 0 ? true : false;
        }
        /// <summary>
        /// 区域是否被引用
        /// </summary>
        /// <param name="AutoID"></param>
        /// <returns></returns>
        public bool AreaIsUse(int AutoID)
        {
            DataTable result = null;
            string sql = "select * from Rogs_Dough where farea=@AutoID";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(sql);
            base.database.AddInParameter(sqlStringCommand, "AutoID", DbType.String, AutoID);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                result = DataHelper.ConverDataReaderToDataTable(reader);
            }
            if( result.Rows.Count>0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 删除区域
        /// </summary>
        /// <param name="AutoID"></param>
        /// <returns></returns>
        public bool DelRogs_Dough_Area(int AutoID)
        {
            string strSql = "delete from Rogs_Dough_Area ";
            strSql += " where AutoID=@AutoID";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(strSql);
            base.database.AddInParameter(sqlStringCommand, "AutoID", DbType.Int32, AutoID);
            int intRel = base.database.ExecuteNonQuery(sqlStringCommand);
            return intRel > 0 ? true : false;
        }
        public List<Rogs_Dough> GetRogsDoughAllList()
        {
            string sql = "select * from Rogs_Dough order by Fperiod desc,farea asc";

            List<Rogs_Dough> result = new List<Rogs_Dough>();
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(sql);
            using (IDataReader objReader = base.database.ExecuteReader(sqlStringCommand))
            {
                result = DataHelper.ReaderToList<Rogs_Dough>(objReader).ToList();
            }
            return result;

        }

        /// 获取正常奖金发放列表
        public DbQueryResult GetRogs_Dmoney_CountList(ProductQuery query)
        {
            string selectFields = "AutoID, UserId, Fperiod, case when Fplan=2 then '加盟店' when Fplan=3 then '代理商' when Fplan=4 then '产品股东' when Fplan=5 then '星级股东' when Fplan=6 then '一星股东' when Fplan=7 then '二星股东' when Fplan=8 then '三星股东' when Fplan=9 then '功勋领袖' else '普通会员' end as Fplan, Fuser, Finput, Dmoney, Nmoney, Fmoney, convert(varchar(100), Fdaytime, 20)as Fdaytime,Fstate,(case when fstate=2 then '已发放' else '未发放' end)as FstateName";
            return DataHelper.PagingByRownumber(query.PageIndex, query.PageSize, query.SortBy, query.SortOrder, query.IsCount, "Rogs_Dmoney_Count ", "AutoID", "fstate=1", selectFields);


        }
        /// 获取锁定奖金发放列表

        public DbQueryResult GetRogs_Smoney_CountList(ProductQuery query)
        {
            string selectFields = "AutoID, UserId, Fperiod, case when Fplan=2 then '加盟店' when Fplan=3 then '代理商' when Fplan=4 then '产品股东' when Fplan=5 then '星级股东' when Fplan=6 then '一星股东' when Fplan=7 then '二星股东' when Fplan=8 then '三星股东' when Fplan=9 then '功勋领袖' else '普通会员' end as Fplan, Fuser, Finput, Dmoney, Nmoney, Fmoney, convert(varchar(100), Fdaytime, 20)as Fdaytime,Fstate,(case when fstate=2 then '已发放' else '未发放' end)as FstateName";
            return DataHelper.PagingByRownumber(query.PageIndex, query.PageSize, query.SortBy, query.SortOrder, query.IsCount, "Rogs_Dmoney_Count_Lock ", "AutoID", "1=1", selectFields);

        }
        /// <summary>
        /// 奖金动态发放
        /// </summary>
        /// <returns></returns>
        public bool FFData()
        {
            DbCommand storedProcCommand = base.database.GetStoredProcCommand("cp_Rogs_Hubei_Clear");
            base.database.ExecuteDataSet(storedProcCommand);
            return true;
            //DbCommand sqlStringCommand = base.database.GetSqlStringCommand("update Rogs_Dmoney_Count set FSTATE=1 WHERE FSTATE<>1");
            //return base.database.ExecuteNonQuery(sqlStringCommand) > 0;
        }
        /// <summary>
        /// 获取会员列表
        /// </summary>
        /// <returns></returns>
        public List<aspnet_Members> Getaspnet_MembersList(int MainID)
        {
            string sql = "select a.UserId,a.username,a.RealName,(case when b.fuser is null then '否' else '是' end)as ischeck";
            sql += " from aspnet_Members a left join Rogs_Dough_OutMember b on a.UserId = b.Fuser";
            //sql += " and b.MainID =@MainID";
            sql += " order by a.username ";

            List<aspnet_Members> result = new List<aspnet_Members>();
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(sql);
            //base.database.AddInParameter(sqlStringCommand, "MainID", DbType.Int32, MainID);
            using (IDataReader objReader = base.database.ExecuteReader(sqlStringCommand))
            {
                result = DataHelper.ReaderToList<aspnet_Members>(objReader).ToList();
            }
            return result;

        }
        /// <summary>
        /// 设置黑名单
        /// </summary>
        /// <param name="MainID"></param>
        /// <param name="userids"></param>
        /// <returns></returns>
        public bool SetOutMembers(int MainID,string userids)
        {
            try
            {
                string strSql = "delete from Rogs_Dough_OutMember ";
                //strSql += " where MainID=@MainID";
                DbCommand sqlStringCommand = base.database.GetSqlStringCommand(strSql);
                //base.database.AddInParameter(sqlStringCommand, "MainID", DbType.Int32, MainID);
                int intRel = base.database.ExecuteNonQuery(sqlStringCommand);
                foreach (string sid in userids.Split(','))
                {
                    if (sid != "")
                    {
                        string strSql2 = "insert into Rogs_Dough_OutMember (Fuser)";
                        strSql2 += " values ";
                        strSql2 += "(@Fuser)";
                        DbCommand sqlStringCommand2 = base.database.GetSqlStringCommand(strSql2);
                        base.database.AddInParameter(sqlStringCommand2, "Fuser", DbType.String, sid);
                        int intRel2 = base.database.ExecuteNonQuery(sqlStringCommand2);
                    }

                }
                return true;
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// 奖金静态发放
        /// </summary>
        /// <returns></returns>
        public bool Exec_cp_Rogs_Smoney_Clear(int value)
        {
            DbCommand storedProcCommand = base.database.GetStoredProcCommand("cp_Rogs_Hubei_Clear_Lock");
            base.database.AddInParameter(storedProcCommand, "autoid", DbType.Int32, value);
            base.database.ExecuteDataSet(storedProcCommand);
            return true;

        }
        /// <summary>
        /// 获取区域列表
        /// </summary>
        /// <returns></returns>
        [CLSCompliant(false)]
        public DbQueryResult GetRogs_Dough_AreaList(ProductQuery query)
        {
            //StringBuilder stringBuilder = new StringBuilder();
            //stringBuilder.Append(" SaleStatus=" + 1);
            string selectFields = "*,''as FareaName,(case when Fdisplay =0 then '不显示' else '显示' end)as FdisplayName";
            //return DataHelper.PagingByRownumber(query.PageIndex, query.PageSize, query.SortBy, query.SortOrder, query.IsCount, "Rogs_Dough_Area", "ProductId", stringBuilder.ToString(), selectFields);
            return DataHelper.PagingByRownumber(query.PageIndex, query.PageSize, query.SortBy, query.SortOrder, query.IsCount, "Rogs_Dough_Area", "AutoID", string.Empty, selectFields);


        }

        /// 获取拼团分页

        public DbQueryResult GetRogs_DoughList(ProductQuery query,string strWhere)
        {

            string selectFields = "a.*,b.farea as FareaName,(case when Fstate =0 then '待开' else (case when Fstate=1 then '抢购' else (case when Fstate=2 then '已满' else(case when Fstate=3 then '暂停' else '完成' end) end)end) end)as FstateName,(case when Fclear =0 then '未清算' else '清算完成' end)as FclearName,(case when a.Fdisplay =0 then '不显示' else '显示' end)as FdisplayName";
            return DataHelper.PagingByRownumber(query.PageIndex, query.PageSize, query.SortBy, query.SortOrder, query.IsCount, "Rogs_Dough a inner join Rogs_Dough_Area b on a.farea=b.autoid", "a.AutoID",strWhere, selectFields);


        }
        /// 2024/12/23 根据获取拼团分页改写 湖北活动列表

        public DbQueryResult GetRogs_HubeiDay(ProductQuery query, string strWhere)
        {

            string selectFields = "AutoId,Period,FAmount,OrderSum,(case when FType =1 then '报单' else (case when FType=2 then '复购' else (case when FType=3 then '拓客' else(case when FType=4 then '福利' else '其他' end) end)end) end) as FType,(case when FinishState =1 then '未清算' when FinishState=2 then '核算中...' else '清算完成' end)as FinishState,convert(varchar(100), CreateDate, 20) as CreateDate,convert(varchar(100), ProcessDate, 20) as ProcessDate";
            return DataHelper.PagingByRownumber(query.PageIndex, query.PageSize, query.SortBy, query.SortOrder, query.IsCount, "Rogs_HubeiDay", "AutoID", strWhere, selectFields);


        }

        /// <summary>
        /// 获取系统日志
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public DbQueryResult GetRogs_ErrorList(ProductQuery query)
        {

            return DataHelper.PagingByRownumber(query.PageIndex, query.PageSize, query.SortBy, query.SortOrder, query.IsCount, "Rogs_Error", "a.AutoID", "", "*");


        }
        /// <summary>
        /// 静态核定
        /// </summary>
        /// <returns></returns>
        public bool exec_cp_Rogs_Smoney_Check(string strdate)
        {
            DbCommand storedProcCommand = base.database.GetStoredProcCommand("cp_Rogs_Day_Process");
            base.database.AddInParameter(storedProcCommand, "@Fperiod", DbType.Int32, DateTime.Parse(strdate).ToString("yyyyMMdd"));
            base.database.ExecuteDataSet(storedProcCommand);
            return true;
        }
    }
}
