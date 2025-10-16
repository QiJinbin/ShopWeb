namespace Hidistro.UI.SaleSystem.CodeBehind
{
    using Hidistro.Context;
    using Hidistro.Entities.NewTwoDev;
    using Hidistro.SaleSystem.NewTwoDev;
    using Hidistro.UI.Common.Controls;
    using System;
    using System.Collections.Generic;
    using System.Web.UI.HtmlControls;
    using System.Web.UI.WebControls;

    public class WAPNewGetMoney : WAPTemplatedWebControl
    {
        private Repeater rptvShipping;
        private HtmlAnchor aLinkToAdd;
        private SiteSettings setting = SettingsManager.GetMasterSettings();

        protected override void AttachChildControls()
        {
            this.rptvShipping = (Repeater) this.FindControl("rptvShipping");
            this.aLinkToAdd = (HtmlAnchor) this.FindControl("aLinkToAdd");
            this.aLinkToAdd.HRef = "/Wapshop/NewGetMoneyAdd.aspx";
            List<Rogs_MemberAccount_GetMoney> memberActGetMoneyByUserID = BizProjcess.GetMemberActGetMoneyByUserID(HiContext.Current.UserId);
            foreach (Rogs_MemberAccount_GetMoney money in memberActGetMoneyByUserID)
            {
                int? faudit = money.Faudit;
                money.Showaudit = !((faudit != null) && money.Equals("1")) ? "未审核" : "已审核";
            }
            if (memberActGetMoneyByUserID != null)
            {
                this.rptvShipping.DataSource = memberActGetMoneyByUserID;
                this.rptvShipping.DataBind();
            }
            PageTitle.AddSiteNameTitle("提现申请");
        }

        protected override void OnInit(EventArgs e)
        {
            if (ReferenceEquals(this.SkinName, null))
            {
                this.SkinName = "skin-NewGetMoney.html";
            }
            base.OnInit(e);
        }
    }
}
