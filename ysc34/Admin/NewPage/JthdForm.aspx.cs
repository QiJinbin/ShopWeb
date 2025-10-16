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
using Hidistro.Entities.NewPage;
using Hidistro.SqlDal.NewPage;

namespace ysc34.Admin.NewPage
{
    public partial class JthdForm : AdminPage
    {
        NewPageDao dao = new NewPageDao();
        private int AutoID = 0;
        protected override void OnInitComplete(EventArgs e)
        {
            base.OnInitComplete(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            txtFtime.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        protected void txtFtime_TextChanged(object sender, EventArgs e)
        {
            hidval.Value = txtFtime.Text;
        }

        protected void btnSubmitMemberRanks_Click(object sender, EventArgs e)
        {
            string date = txtFtime.Text;
            
            NewPageDao dao = new NewPageDao();
            bool bln = dao.exec_cp_Rogs_Smoney_Check(date);
            if (bln)
            {
                this.ShowMsg("执行成功", false);
                Response.Redirect("RogsDoughClearList.aspx");
                return;
            }
            this.ShowMsg("执行失败", false);
        }
    }
}