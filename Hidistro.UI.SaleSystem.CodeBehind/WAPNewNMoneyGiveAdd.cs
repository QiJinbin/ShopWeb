namespace Hidistro.UI.SaleSystem.CodeBehind
{
    using Hidistro.Context;
    using Hidistro.UI.Common.Controls;
    using System;
    using System.Web.UI;
    using System.Web.UI.HtmlControls;

    [ParseChildren(true)]
    public class WAPNewNMoneyGiveAdd : WAPTemplatedWebControl
    {
        private HtmlInputText shipTo;
        private HtmlInputText cellphone;

        protected override void AttachChildControls()
        {
            this.shipTo = (HtmlInputText) this.FindControl("shipTo");
            this.cellphone = (HtmlInputText) this.FindControl("cellphone");
            SiteSettings masterSettings = SettingsManager.GetMasterSettings();
            PageTitle.AddSiteNameTitle("添加转账记录");
        }

        protected override void OnInit(EventArgs e)
        {
            if (ReferenceEquals(this.SkinName, null))
            {
                this.SkinName = "skin-NewNMoneyGiveAdd.html";
            }
            base.OnInit(e);
        }
    }
}
