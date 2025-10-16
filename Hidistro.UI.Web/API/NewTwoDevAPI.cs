using Hidistro.Context;
using Hidistro.Core;
using Hidistro.Core.Entities;
using Hidistro.Core.Enums;
using Hidistro.Core.Urls;
using Hidistro.Entities;
using Hidistro.Entities.NewTwoDev;
using Hidistro.Entities.Comments;
using Hidistro.Entities.Commodities;
using Hidistro.Entities.Depot;
using Hidistro.Entities.Members;
using Hidistro.Entities.Orders;
using Hidistro.Entities.Promotions;
using Hidistro.Entities.Sales;
using Hidistro.Entities.VShop;
using Hidistro.Messages;
using Hidistro.SaleSystem;
using Hidistro.SaleSystem.Catalog;
using Hidistro.SaleSystem.Comments;
using Hidistro.SaleSystem.Commodities;
using Hidistro.SaleSystem.Depot;
using Hidistro.SaleSystem.Member;
using Hidistro.SaleSystem.NewTwoDev;
using Hidistro.SaleSystem.Members;
using Hidistro.SaleSystem.Promotions;
using Hidistro.SaleSystem.Sales;
using Hidistro.SaleSystem.Shopping;
using Hidistro.SaleSystem.Statistics;
using Hidistro.SaleSystem.Store;
using Hidistro.SaleSystem.Vshop;
using Hidistro.SqlDal.Commodities;
using Hidistro.SqlDal.Members;
using Hidistro.UI.Common.Controls;
using Hidistro.UI.SaleSystem.CodeBehind;
using Hidistro.UI.Web.AppShop;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Senparc.Weixin.MP.CommonAPIs;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace Hidistro.UI.Web.API
{
    public class NewTwoDevAPI : IHttpHandler, IRequiresSessionState
    {
        private IDictionary<string, string> jsondict = new Dictionary<string, string>();

        private Regex emailR = new Regex("^\\w+((-\\w+)|(\\.\\w+))*\\@[A-Za-z0-9]+((\\.|-)[A-Za-z0-9]+)*\\.[A-Za-z0-9]+$", RegexOptions.Compiled);

        private Regex cellphoneR = new Regex("^0?(13|15|18|14|17)[0-9]{9}$", RegexOptions.Compiled);

        private object lockCopyRedEnvelope = new object();

        private static object submitLock = new object();

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }

        public void ProcessRequest(HttpContext context)
        {
            string text = context.Request["action"];
            switch (text)
            {

                case "SubmitMemberGiveMoney":
                    this.SubmitMemberGiveMoney(context);
                    break;
            }
        }
        private BalanceDrawRequestInfo GetBalanceDrawRequestInfo(HttpContext context)
        {
            BalanceDrawRequestInfo balanceDrawRequestInfo = new BalanceDrawRequestInfo();
            balanceDrawRequestInfo.UserId = HiContext.Current.UserId;
            balanceDrawRequestInfo.UserName = HiContext.Current.User.UserName;
            balanceDrawRequestInfo.RequestTime = DateTime.Now;
            int num = 0;
            if (!string.IsNullOrEmpty(context.Request["drawtype"]))
            {
                OnLinePayment onLinePayment;
                switch (Globals.UrlDecode(context.Request["drawtype"]).ToInt(0))
                {
                    case 2:
                        {
                            balanceDrawRequestInfo.IsWeixin = true;
                            BalanceDrawRequestInfo balanceDrawRequestInfo3 = balanceDrawRequestInfo;
                            onLinePayment = OnLinePayment.NoPay;
                            balanceDrawRequestInfo3.RequestState = onLinePayment.GetHashCode().ToNullString();
                            break;
                        }
                    case 3:
                        {
                            balanceDrawRequestInfo.IsAlipay = true;
                            BalanceDrawRequestInfo balanceDrawRequestInfo2 = balanceDrawRequestInfo;
                            onLinePayment = OnLinePayment.NoPay;
                            balanceDrawRequestInfo2.RequestState = onLinePayment.GetHashCode().ToNullString();
                            break;
                        }
                }
            }
            if (!string.IsNullOrEmpty(context.Request["RealName"]))
            {
                balanceDrawRequestInfo.AlipayRealName = Globals.UrlDecode(context.Request["RealName"]);
            }
            else
            {
                balanceDrawRequestInfo.AlipayRealName = string.Empty;
            }
            if (!string.IsNullOrEmpty(context.Request["Code"]))
            {
                balanceDrawRequestInfo.AlipayCode = Globals.UrlDecode(context.Request["Code"]);
            }
            else
            {
                balanceDrawRequestInfo.AlipayCode = string.Empty;
            }
            if (!string.IsNullOrEmpty(context.Request["BankName"]))
            {
                balanceDrawRequestInfo.BankName = Globals.UrlDecode(context.Request["BankName"]);
            }
            else
            {
                balanceDrawRequestInfo.BankName = string.Empty;
            }
            if (!string.IsNullOrEmpty(context.Request["AccountName"]))
            {
                balanceDrawRequestInfo.AccountName = Globals.UrlDecode(context.Request["AccountName"]);
            }
            else
            {
                balanceDrawRequestInfo.AccountName = string.Empty;
            }
            if (!string.IsNullOrEmpty(context.Request["MerchantCode"]))
            {
                balanceDrawRequestInfo.MerchantCode = Globals.UrlDecode(context.Request["MerchantCode"]);
            }
            else
            {
                balanceDrawRequestInfo.MerchantCode = string.Empty;
            }
            decimal amount = default(decimal);
            if (!string.IsNullOrEmpty(context.Request["Amount"]) && decimal.TryParse(context.Request["Amount"], out amount))
            {
                balanceDrawRequestInfo.Amount = amount;
            }
            else
            {
                balanceDrawRequestInfo.Amount = decimal.Zero;
            }
            if (!string.IsNullOrEmpty(context.Request["Remark"]))
            {
                balanceDrawRequestInfo.Remark = Globals.UrlDecode(context.Request["Remark"]);
            }
            else
            {
                balanceDrawRequestInfo.Remark = string.Empty;
            }
            return balanceDrawRequestInfo;
        }

        public void SubmitMemberGiveMoney(HttpContext context)
        {
            string userName = context.Request["shipTo"].ToNullString();
            string cellphone = context.Request["cellphone"].ToNullString();
            int Nmoney = context.Request["Nmoney"].ToInt(0);
            context.Response.ContentType = "application/json";
            Hidistro.Entities.Members.MemberInfo user = HiContext.Current.User;
            BalanceDrawRequestInfo balanceDrawRequestInfo = this.GetBalanceDrawRequestInfo(context);
            decimal num = user.Balance - user.RequestBalance - Nmoney;
            decimal numMin = 200;
 
            if ((Nmoney < numMin) || (num<0))
            {
                this.ShowMessage(context, "转账付款金额不足或者低于200！", true);
            }
            else
            {
                Hidistro.Entities.Members.MemberInfo memberInfo2 = MemberProcessor.VerifyUser(userName, cellphone);
                if (memberInfo2 == null)
                {
                    this.ShowMessage(context, "转入的手机有误！", true);
                }
                else
                {
                    //后写入转账表
                    Rogs_MemberAccount_GiveNMoney memberInfo3 =new Rogs_MemberAccount_GiveNMoney();
                    memberInfo3.Fusersend = user.UserId.ToInt();
                    memberInfo3.Fuserrev = memberInfo2.UserId.ToInt();
                    memberInfo3.Nmoney = Nmoney;
                    memberInfo3.Fdaytime = DateTime.Now;
                        BizProjcess.AddMemberActGiveMoney(memberInfo3);
                        this.ShowMessage(context, "转账成功！", true);

                    //if (BizProjcess.GetMemberActGiveMoney(memberInfo3))
                    //{
                    //    BizProjcess.AddMemberActGiveMoney(memberInfo3);
                    //    this.ShowMessage(context, "转账成功！", true);
                    //}
                    //else
                    //{
                    //    this.ShowMessage(context, "今日已转账过一次！", true);
                    //}

                }
            }
        }

 

        private void SaveBalance(int UserId, decimal Amount)
        {
            Hidistro.Entities.Members.MemberInfo user = Users.GetUser(UserId);
            decimal balance = user.Balance + Amount;
            BalanceDetailInfo balanceDetailInfo = new BalanceDetailInfo();
            balanceDetailInfo.UserId = UserId;
            balanceDetailInfo.UserName = user.UserName;
            balanceDetailInfo.TradeDate = DateTime.Now;
            balanceDetailInfo.TradeType = TradeTypes.Commission;
            balanceDetailInfo.Income = Amount;
            balanceDetailInfo.Balance = balance;
            MemberProcessor.AddSplittinDrawBalance(balanceDetailInfo);
        }



        public void ShowMessage(HttpContext context, string msg, bool IsError = true)
        {
            if (IsError)
            {
                context.Response.Write("{\"success\":\"false\",\"msg\":\"" + msg + "\"}");
            }
            else
            {
                context.Response.Write("{\"success\":\"true\",\"msg\":\"" + msg + "\"}");
            }
        }

        public void ShowMessageAndCode(HttpContext context, string msg, int msgCode)
        {
            context.Response.Write("{\"Status\":\"" + msgCode + "\",\"msg\":\"" + msg + "\"}");
        }


        private string GenerateUsername(int length)
        {
            return this.GenerateRndString(length, "h");
        }

        private string GenerateUsername()
        {
            return this.GenerateRndString(10, "h");
        }

        private string GenerateUsername(int length, string prex)
        {
            return this.GenerateRndString(length, prex);
        }

        private string GeneratePassword()
        {
            return this.GenerateRndString(8, "");
        }

        private string GenerateRndString(int length, string prefix)
        {
            string text = string.Empty;
            Random random = new Random();
            while (text.Length < 10)
            {
                int num = random.Next();
                text += ((char)((num % 3 != 0) ? ((ushort)(48 + (ushort)(num % 10))) : ((ushort)(97 + (ushort)(num % 26))))).ToString();
            }
            return prefix + text;
        }

        private string GetErrorJosn(int errorCode, string errorMsg)
        {
            return JsonConvert.SerializeObject(new
            {
                ErrorResponse = new
                {
                    ErrorCode = errorCode,
                    ErrorMsg = errorMsg
                }
            });
        }

        private string GetAccessToken(bool getNew = true)
        {
            SiteSettings masterSettings = SettingsManager.GetMasterSettings();
            string format = "https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={0}&secret={1}";
            format = string.Format(format, masterSettings.WeixinAppId, masterSettings.WeixinAppSecret);
            string empty = string.Empty;
            try
            {
                return AccessTokenContainer.TryGetToken(masterSettings.WeixinAppId, masterSettings.WeixinAppSecret, getNew);
            }
            catch (Exception ex)
            {
                IDictionary<string, string> dictionary = new Dictionary<string, string>();
                dictionary.Add("access_tokenurl", format);
                Globals.WriteExceptionLog(ex, null, "GetAccessTokenEx");
            }
            return empty;
        }

 

        private string GenerateNonceStr()
        {
            return Guid.NewGuid().ToString().Replace("-", "");
        }

        private string GenerateTimeStamp()
        {
            return Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalSeconds).ToString();
        }

        private string GetSignature(string jsapiticket, string noncestr, string timestamp, string url)
        {
            string s = $"jsapi_ticket={jsapiticket}&noncestr={noncestr}&timestamp={timestamp}&url={url}";
            SHA1 sHA = new SHA1CryptoServiceProvider();
            byte[] bytes = Encoding.Default.GetBytes(s);
            byte[] value = sHA.ComputeHash(bytes);
            string text = BitConverter.ToString(value);
            return text.Replace("-", "").ToLower();
        }

        private static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
        {
            return true;
        }
    }
}
