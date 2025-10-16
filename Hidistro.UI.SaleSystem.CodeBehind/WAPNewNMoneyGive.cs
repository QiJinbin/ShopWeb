namespace Hidistro.UI.SaleSystem.CodeBehind
{
    using Hidistro.Context;
    using Hidistro.Core;
    using Hidistro.Entities.NewTwoDev;
    using Hidistro.SaleSystem.NewTwoDev;
    using Hidistro.UI.Common.Controls;
    using System;
    using System.Collections.Generic;
    using System.Web.UI.HtmlControls;
    using System.Web.UI.WebControls;

    public class WAPNewNMoneyGive : WAPTemplatedWebControl
    {
        private Repeater rptvShipping;
        private HtmlAnchor aLinkToAdd;
        private SiteSettings setting = SettingsManager.GetMasterSettings();

        protected override void AttachChildControls()
        {
            this.rptvShipping = (Repeater) this.FindControl("rptvShipping");
            this.aLinkToAdd = (HtmlAnchor) this.FindControl("aLinkToAdd");
            this.aLinkToAdd.HRef = "/Wapshop/NewNMoneyGiveAdd.aspx";
            if (!string.IsNullOrEmpty(this.Page.Request.QueryString["returnUrl"]))
            {
                HtmlAnchor aLinkToAdd = this.aLinkToAdd;
                aLinkToAdd.HRef = aLinkToAdd.HRef + "?returnUrl=" + Globals.UrlEncode(this.Page.Request.QueryString["returnUrl"]);
            }
            int userId = HiContext.Current.UserId;
            List<Rogs_MemberAccount_GiveNMoney> memberActGiveMoneyByUserID = BizProjcess.GetMemberActGiveMoneyByUserID(userId);
            foreach (Rogs_MemberAccount_GiveNMoney money in memberActGiveMoneyByUserID)
            {
                int? fusersend = money.Fusersend;
                if (fusersend.Equals(userId))
                {
                    money.showType = "支出";
                    money.showRealName = money.revRealName;
                    continue;
                }
                money.showType = "收入";
                money.showRealName = money.sendRealName;
            }
            if (memberActGiveMoneyByUserID != null)
            {
                this.rptvShipping.DataSource = memberActGiveMoneyByUserID;
                this.rptvShipping.DataBind();
            }
            PageTitle.AddSiteNameTitle("储值转账");
        }

        protected override void OnInit(EventArgs e)
        {
            if (ReferenceEquals(this.SkinName, null))
            {
                this.SkinName = "skin-NewNMoneyGive.html";
            }
            base.OnInit(e);
        }
    }
}
