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

namespace Hidistro.UI.Web.Admin.NewPage
{
    [PrivilegeCheck(Privilege.MemberGrades)]
    public class Liquidation_Form : AdminPage
    {
        private int AutoID = 0;

        protected PlanDropDownList drpArea;

        protected DisplayRadioButtonList display;

        protected StateRadioButtonList state;
        protected Button btnSubmitMemberRanks;


        protected override void OnInitComplete(EventArgs e)
        {
            base.OnInitComplete(e);
            this.btnSubmitMemberRanks.Click += this.btnSubmitMemberRanks_Click;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                this.drpArea.AllowNull = false;
                this.drpArea.DataBind();
                this.display.DataBind();
                this.state.DataBind();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSubmitMemberRanks_Click(object sender, EventArgs e)
        {
            string text = string.Empty;
            try
            {

                int.TryParse(this.Page.Request.QueryString["AutoID"], out this.AutoID);
                Rogs_Dough entity = new Rogs_Dough();
                entity.AutoID = AutoID;
                entity.Farea = Convert.ToInt32(this.drpArea.SelectedValue);

                DataTable dt = BizProjcess.GetGroupBuyByID(this.AutoID);
                //if (dt.Rows.Count > 0)
                //{
                //    if (BizProjcess.EditRogsDough(entity,null))
                //        this.ShowMsg("修改成功", false);
                //    else
                //        this.ShowMsg("修改失败", false);
                //}
                //else
                //{
                //    if (BizProjcess.AddRogsDough(entity,null))
                //        this.ShowMsg("添加成功", false);
                //    else
                //        this.ShowMsg("添加失败", false);
                //}
            }
            catch (SystemException ex)
            {
                this.ShowMsg(ex.Message, false);
            }
        }
    }
}
