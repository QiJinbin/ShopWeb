namespace Hidistro.SqlDal.NewTwoDev
{
    using Hidistro.Core;
    using Hidistro.Core.Helper;
    using Hidistro.Entities.Members;
    using Hidistro.Entities.NewTwoDev;
    using Hidistro.SqlDal;
    using Microsoft.Practices.EnterpriseLibrary.Data;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Linq;

    public class NewTwoDevDao : BaseDao
    {
        protected Database database = DatabaseFactory.CreateDatabase();

        public bool AddDoughDetail(Rogs_Dough_Detail entity)
        {
            string query = "insert into Rogs_Dough_Detail (MainID,Fperiod,ThisAmount,AddUp,Fuser,Fdaytime,Fsource,Medal,FGuID) values " + "(@MainID,@Fperiod,@ThisAmount,@AddUp,@Fuser,@Fdaytime,@Fsource,@Medal,@FGuID)";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "MainID", DbType.Int32, entity.MainID);
            base.database.AddInParameter(sqlStringCommand, "Fperiod", DbType.Int32, entity.Fperiod);
            base.database.AddInParameter(sqlStringCommand, "ThisAmount", DbType.Int32, entity.ThisAmount);
            base.database.AddInParameter(sqlStringCommand, "AddUp", DbType.Int32, entity.AddUp);
            base.database.AddInParameter(sqlStringCommand, "Fuser", DbType.Int32, entity.Fuser);
            base.database.AddInParameter(sqlStringCommand, "Fdaytime", DbType.DateTime, entity.Fdaytime);
            base.database.AddInParameter(sqlStringCommand, "Fsource", DbType.Int32, entity.Fsource);
            base.database.AddInParameter(sqlStringCommand, "Medal", DbType.Int32, entity.Medal);
            base.database.AddInParameter(sqlStringCommand, "FGuID", DbType.String, entity.FGuID);
            return (base.database.ExecuteNonQuery(sqlStringCommand) >= 3);
        }

        public bool AddMemberActGetMoney(Rogs_MemberAccount_GetMoney entity)
        {
            string query = "insert into Rogs_MemberAccount_GetMoney (Fuser,Fmoney,Fcharge,Faudit,Fdaytime,Fmanageruserid)" + " values " + "(@Fuser,@Fmoney,@Fcharge,@Faudit,@Fdaytime,@Fmanageruserid)";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "Fuser", DbType.Int32, entity.Fuser);
            base.database.AddInParameter(sqlStringCommand, "Fmoney", DbType.Decimal, entity.Fmoney);
            base.database.AddInParameter(sqlStringCommand, "Fcharge", DbType.Decimal, entity.Fcharge);
            base.database.AddInParameter(sqlStringCommand, "Faudit", DbType.Int32, entity.Faudit);
            base.database.AddInParameter(sqlStringCommand, "Fdaytime", DbType.DateTime, entity.Fdaytime);
            base.database.AddInParameter(sqlStringCommand, "Fmanageruserid", DbType.Int32, entity.Fmanageruserid);
            return (base.database.ExecuteNonQuery(sqlStringCommand) > 0);
        }

        public bool AddMemberActGiveMoney(Rogs_MemberAccount_GiveNMoney entity)
        {
            string query = "insert into Rogs_MemberAccount_GiveNMoney (Fusersend,Fuserrev,Nmoney,Fdaytime)" + " values " + "(@Fusersend,@Fuserrev,@Nmoney,@Fdaytime)";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "Fusersend", DbType.Int32, entity.Fusersend);
            base.database.AddInParameter(sqlStringCommand, "Fuserrev", DbType.Int32, entity.Fuserrev);
            base.database.AddInParameter(sqlStringCommand, "Nmoney", DbType.Decimal, entity.Nmoney);
            base.database.AddInParameter(sqlStringCommand, "Fdaytime", DbType.DateTime, entity.Fdaytime);
            return (base.database.ExecuteNonQuery(sqlStringCommand) >= 3);
        }
        public bool GetMemberActGiveMoney(Rogs_MemberAccount_GiveNMoney entity)
        {
            DataTable result = null;
            string query = "select COUNT(*) AS TCOUNT from Rogs_MemberAccount_GiveNMoney where  CAST(Fdaytime AS DATE) = CAST(GETDATE() AS DATE) and Fusersend=@Fusersend";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "Fusersend", DbType.Int32, entity.Fusersend);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                result = DataHelper.ConverDataReaderToDataTable(reader);
            }
            if (result.Rows[0][0].ToInt() > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool AddRogsDough(Rogs_Dough entity)
        {
            entity.Fclear = 0;
            string query = "insert into Rogs_Dough (Farea,FstartTime,FendTime,Ftime,Famount,Finishamount,Fperiod,Fclear,Fstate,Fdisplay,Fupamount)" + " values " + "(@Farea,@FstartTime,@FendTime,@Ftime,@Famount,@Finishamount,@Fperiod,@Fclear,@Fstate,@Fdisplay,@Fupamount)";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "Farea", DbType.Int32, entity.Farea);
            base.database.AddInParameter(sqlStringCommand, "FstartTime", DbType.DateTime, entity.FstartTime);
            base.database.AddInParameter(sqlStringCommand, "FendTime", DbType.DateTime, entity.FendTime);
            base.database.AddInParameter(sqlStringCommand, "Ftime", DbType.String, entity.Ftime);
            base.database.AddInParameter(sqlStringCommand, "Famount", DbType.Int32, entity.Famount);
            base.database.AddInParameter(sqlStringCommand, "Finishamount", DbType.Int32, entity.Finishamount);
            base.database.AddInParameter(sqlStringCommand, "Fperiod", DbType.Int32, entity.Fperiod);
            base.database.AddInParameter(sqlStringCommand, "Fclear", DbType.Int32, entity.Fclear);
            base.database.AddInParameter(sqlStringCommand, "Fstate", DbType.Int32, entity.Fstate);
            base.database.AddInParameter(sqlStringCommand, "Fdisplay", DbType.Int32, entity.Fdisplay);
            base.database.AddInParameter(sqlStringCommand, "Fupamount", DbType.Int32, entity.Fupamount);
            return (base.database.ExecuteNonQuery(sqlStringCommand) > 0);
        }

        public bool DeleteRogsDough(int AutoID)
        {
            string query = "delete from Rogs_Dough where AutoID=@AutoID";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "AutoID", DbType.Int32, AutoID);
            return (base.database.ExecuteNonQuery(sqlStringCommand) > 0);
        }

        public bool EditRogsDough(Rogs_Dough entity)
        {
            string query = "update Rogs_Dough set Farea=@Farea,FstartTime=@FstartTime,FendTime=@FendTime,Ftime=@Ftime,Famount=@Famount," + "Fperiod=@Fperiod,Fstate=@Fstate,Fdisplay=@Fdisplay,Fupamount=@Fupamount " + "where AutoID=@AutoID";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "Farea", DbType.Int32, entity.Farea);
            base.database.AddInParameter(sqlStringCommand, "FstartTime", DbType.DateTime, entity.FstartTime);
            base.database.AddInParameter(sqlStringCommand, "FendTime", DbType.DateTime, entity.FendTime);
            base.database.AddInParameter(sqlStringCommand, "Ftime", DbType.String, entity.Ftime);
            base.database.AddInParameter(sqlStringCommand, "Famount", DbType.Int32, entity.Famount);
            base.database.AddInParameter(sqlStringCommand, "Finishamount", DbType.Int32, entity.Finishamount);
            base.database.AddInParameter(sqlStringCommand, "Fperiod", DbType.Int32, entity.Fperiod);
            base.database.AddInParameter(sqlStringCommand, "Fstate", DbType.Int32, entity.Fstate);
            base.database.AddInParameter(sqlStringCommand, "Fdisplay", DbType.Int32, entity.Fdisplay);
            base.database.AddInParameter(sqlStringCommand, "Fupamount", DbType.Int32, entity.Fupamount);
            base.database.AddInParameter(sqlStringCommand, "AutoID", DbType.Int32, entity.AutoID);
            return (base.database.ExecuteNonQuery(sqlStringCommand) > 0);
        }

        public List<MemberInfo> GetAllUserMember()
        {
            DataTable table = null;
            string query = "select * from aspnet_Members";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                table = DataHelper.ConverDataReaderToDataTable(reader);
            }
            List<MemberInfo> list = new List<MemberInfo>();
            list = table.ToJson().ToList<MemberInfo>();
            foreach (MemberInfo info in list)
            {
                info.UserIdMd5 = Md5Helper.GetJsMd5(info.UserId.ToString());
            }
            return list;
        }

        public DataTable GetAreaList()
        {
            string query = "select * from Rogs_Dough_Area where ISNULL(Fdisplay,0)=1 order by autoid";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }

        public DataTable GetGroupBuyByID(int autoID)
        {
            string query = "select * from Rogs_Dough where AutoID=@AutoID";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "AutoID", DbType.String, autoID);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }

        public DataTable GetGroupBuyDescribeByID(int autoID)
        {
            string query = "select * from Rogs_Dough_Describe where MainID=@AutoID order by FSeq";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "AutoID", DbType.String, autoID);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }

        public bool GetHubeiMemberByID(int UserId)
        {
            DataTable result = null;
            string query = "select * from Rogs_HubeiMember where UserId=@UserId";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "UserId", DbType.Int32, UserId);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                result = DataHelper.ConverDataReaderToDataTable(reader);
            }
            if (result.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool GetHubeiOrderByID(int UserId)
        {
            DataTable result = null;
            string query = "select * from Rogs_HubeiOrder where UserId=@UserId and FState=1";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "UserId", DbType.Int32, UserId);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                result = DataHelper.ConverDataReaderToDataTable(reader);
            }
            if (result.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public DataTable GetGroupBuyListByAreaID(string areaID)
        {
            string query = ("select a.*,b.Farea as fareaname,CONVERT(varchar(100), a.FstartTime, 111) as FstartTimeStr,CONVERT(varchar(100), a.FendTime, 111) as FendTimeStr " + "from Rogs_Dough a inner join Rogs_Dough_Area b on a.Farea=b.AutoID " + "where ISNULL(a.Fdisplay,0)=1 and a.Farea=@AreaID ") + "and datediff(day,FdateTime,getdate())<= 7 and datediff(day,FdateTime,getdate())>= 0 " + " order by Fperiod desc";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "AreaID", DbType.String, areaID);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }

        public DataTable GetGroupUserRuleOut()
        {
            string query = "select * from Rogs_Dough_OutMember";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }

        public DataTable GetMemberActGetMoneyByUserID(int memberId)
        {
            string query = "select * from Rogs_MemberAccount_GetMoney where Fuser=@memberId order by Fdaytime desc";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "memberId", DbType.Int32, memberId);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }

        public DataTable GetMemberActGiveMoneyByUserID(int memberId)
        {
            string query = ("select a.*,b.RealName as sendRealName,c.RealName as revRealName from Rogs_MemberAccount_GiveNMoney a " + "left join aspnet_Members b on a.Fusersend=b.UserId ") + "left join aspnet_Members c on a.Fuserrev=c.UserId " + "where (a.Fusersend=@memberId or a.Fuserrev=@memberId) order by Fdaytime desc";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "memberId", DbType.Int32, memberId);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }

        public DataTable GetRogsDoughDetailByUserID(int userID, int sourceID)
        {
            string query = "select a.*,b.Fstate,c.Farea from Rogs_Dough_Detail a inner join Rogs_Dough b on a.MainID=b.AutoID left join Rogs_Dough_Area c on b.Farea=c.AutoID " + "where a.Fuser=@userID and a.Fsource=@sourceID " + "order by Fdaytime desc ";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "userID", DbType.Int32, userID);
            base.database.AddInParameter(sqlStringCommand, "sourceID", DbType.Int32, sourceID);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }

        public DataTable GetRogsMemberAccountByGroupID(int groupID)
        {
            string query = "select * from Rogs_Dough_Detail where MainID=@groupID";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "groupID", DbType.Int32, groupID);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }

        public DataTable GetRogsMemberAccountByMemGroupID(int memberId, int groupID)
        {
            string query = "select * from Rogs_Dough_Detail where Fuser=@memberId and MainID=@groupID";
            DbCommand sqlStringCommand = base.database.GetSqlStringCommand(query);
            base.database.AddInParameter(sqlStringCommand, "memberId", DbType.Int32, memberId);
            base.database.AddInParameter(sqlStringCommand, "groupID", DbType.Int32, groupID);
            using (IDataReader reader = base.database.ExecuteReader(sqlStringCommand))
            {
                return DataHelper.ConverDataReaderToDataTable(reader);
            }
        }
    }
}
