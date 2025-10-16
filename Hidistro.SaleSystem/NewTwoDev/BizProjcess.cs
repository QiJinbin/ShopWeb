namespace Hidistro.SaleSystem.NewTwoDev
{
    using Hidistro.Core.Helper;
    using Hidistro.Entities.Members;
    using Hidistro.Entities.NewTwoDev;
    using Hidistro.SqlDal.NewTwoDev;
    using Hidistro.SqlDal.Promotions;
    using System;
    using System.Collections.Generic;
    using System.Data;

    public class BizProjcess
    {
        public static int sintBase = 100;

        public static bool AddDoughDetail(Rogs_Dough_Detail entity) => 
            new NewTwoDevDao().AddDoughDetail(entity);

        public static bool AddMemberActGetMoney(Rogs_MemberAccount_GetMoney entity) => 
            new NewTwoDevDao().AddMemberActGetMoney(entity);

        public static bool AddMemberActGiveMoney(Rogs_MemberAccount_GiveNMoney entity) => 
            new NewTwoDevDao().AddMemberActGiveMoney(entity);

        public static bool GetMemberActGiveMoney(Rogs_MemberAccount_GiveNMoney entity) =>
            new NewTwoDevDao().GetMemberActGiveMoney(entity);

        public static bool AddRogsDough(Rogs_Dough entity) => 
            new NewTwoDevDao().AddRogsDough(entity);

        public static bool DeleteRogsDough(int AutoID) => 
            new NewTwoDevDao().DeleteRogsDough(AutoID);

        public static bool EditRogsDough(Rogs_Dough entity) => 
            new NewTwoDevDao().EditRogsDough(entity);

        public static List<MemberInfo> GetAllUserMember() => 
            new NewTwoDevDao().GetAllUserMember();

        public static DataTable GetAreaList() => 
            new NewTwoDevDao().GetAreaList();

        public static DataTable GetGroupBuyByID(int autoID) => 
            new NewTwoDevDao().GetGroupBuyByID(autoID);

        public static DataTable GetGroupBuyDescribeByID(int autoID) => 
            new NewTwoDevDao().GetGroupBuyDescribeByID(autoID);

        public static bool GetHubeiMemberByID(int UserId) =>
            new NewTwoDevDao().GetHubeiMemberByID(UserId);

        public static bool GetHubeiOrderByID(int UserId) =>
            new NewTwoDevDao().GetHubeiOrderByID(UserId);

        public static Rogs_Dough GetGroupBuyInfoByID(int infoID) => 
            new CountDownDao().Get<Rogs_Dough>((long) infoID);

        public static DataTable GetGroupBuyListByAreaID(string areaID) => 
            new NewTwoDevDao().GetGroupBuyListByAreaID(areaID);

        public static DataTable GetGroupUserRuleOut() => 
            new NewTwoDevDao().GetGroupUserRuleOut();

        public static Rogs_MemberAccount GetMemberAcctByID(int memberID) => 
            new CountDownDao().Get<Rogs_MemberAccount>((long) memberID);

        public static List<Rogs_MemberAccount_GetMoney> GetMemberActGetMoneyByUserID(int userID)
        {
            List<Rogs_MemberAccount_GetMoney> list = new List<Rogs_MemberAccount_GetMoney>();
            return new NewTwoDevDao().GetMemberActGetMoneyByUserID(userID).ToJson().ToList<Rogs_MemberAccount_GetMoney>();
        }

        public static List<Rogs_MemberAccount_GiveNMoney> GetMemberActGiveMoneyByUserID(int userID)
        {
            List<Rogs_MemberAccount_GiveNMoney> list = new List<Rogs_MemberAccount_GiveNMoney>();
            return new NewTwoDevDao().GetMemberActGiveMoneyByUserID(userID).ToJson().ToList<Rogs_MemberAccount_GiveNMoney>();
        }

        public static DataTable GetRogsDoughDetailDataByUserID(int userID, int sourceID) => 
            new NewTwoDevDao().GetRogsDoughDetailByUserID(userID, sourceID);

        public static List<Rogs_Dough_Detail> GetRogsDoughDetailListByUserID(int userID, int sourceID)
        {
            List<Rogs_Dough_Detail> list = new List<Rogs_Dough_Detail>();
            return new NewTwoDevDao().GetRogsDoughDetailByUserID(userID, sourceID).ToJson().ToList<Rogs_Dough_Detail>();
        }

        public static DataTable GetRogsMemberAccountByGroupID(int groupID) => 
            new NewTwoDevDao().GetRogsMemberAccountByGroupID(groupID);

        public static DataTable GetRogsMemberAccountByMemGroupID(int memberId, int groupID) => 
            new NewTwoDevDao().GetRogsMemberAccountByMemGroupID(memberId, groupID);
    }
}
