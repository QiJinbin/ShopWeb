using Hidistro.Entities.Members;
using Hidistro.Entities.Store;
using Hidistro.SaleSystem.Members;
using Hidistro.SaleSystem.Store;
using Hidistro.UI.Common.Controls;
using Hishop.Components.Validation;
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Data;
using Hidistro.SaleSystem.NewTwoDev;
using Hidistro.Entities.NewTwoDev;
using Hidistro.SqlDal.NewPage;

namespace ysc34.Admin.NewPage
{
    public partial class Liquidation_Form : AdminPage
    {
        private int AutoID = 0;
        private int Period = 0;
        private int plan = 0;
        protected override void OnInitComplete(EventArgs e)
        {
            base.OnInitComplete(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                this.drpArea.AllowNull = false;
                this.drpArea.DataBind();
                txtAutoID.Text = this.Page.Request.QueryString["AutoID"];
                txtPeriod.Text = this.Page.Request.QueryString["Period"];
            }
        }

        protected void btnSubmitMemberRanks_Click1(object sender, EventArgs e)
        {
            string text = string.Empty;
            try
            {

                int.TryParse(this.Page.Request.QueryString["AutoID"], out this.AutoID);
                int.TryParse(this.Page.Request.QueryString["Period"], out this.Period);
                int.TryParse(this.drpArea.SelectedValue.ToString(), out this.plan);

                NewPageDao dao = new NewPageDao();
                bool bln = dao.LiquidationData(this.AutoID, this.Period, this.plan);
                if (bln)
                {
                    this.ShowMsg("清算成功", false);
                    Response.Redirect("Rogs_Dmoney_CountList.aspx");
                }
                else
                {
                    this.ShowMsg("清算失败", false);
                }
            }
            catch (SystemException ex)
            {
                this.ShowMsg(ex.Message, false);
            }
        }
    }
}