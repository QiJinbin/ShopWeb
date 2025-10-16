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
    public partial class AreaForm : AdminPage
    {
        NewPageDao dao = new NewPageDao();
        private int AutoID = 0;
        protected override void OnInitComplete(EventArgs e)
        {
            base.OnInitComplete(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                this.display.DataBind();
            }
            if (!int.TryParse(this.Page.Request.QueryString["AutoID"], out this.AutoID))
            {
                txtPageType.Text = "add";
                this.display.SelectedValue = 1;
            }
            else
            {
                txtPageType.Text = "edit";
                if (!this.Page.IsPostBack)
                    this.LoadMemberInfo();
            }
        }
        private void LoadMemberInfo()
        {
            DataTable dt = dao.GetAreaById(this.AutoID.ToString());
            if (dt.Rows.Count == 0)
            {
                base.GotoResourceNotFound();
            }
            else
            {
                this.display.SelectedValue = Convert.ToInt32(dt.Rows[0]["Fdisplay"].ToString());
                this.txtFarea.Text = dt.Rows[0]["Farea"].ToString();
            }
        }

        protected void btnSubmitMemberRanks_Click1(object sender, EventArgs e)
        {
            string text = string.Empty;
            try
            {
                if (this.txtFarea.Text.Trim().Equals(""))
                {
                    this.ShowMsg("区域名称不能为空", false);
                    return;
                }
                DataTable dt = dao.GetAreaByName(this.txtFarea.Text.Trim(), AutoID.ToString());
                if (dt.Rows.Count > 0)
                {
                    this.ShowMsg("区域名称已经存在", false);
                    return;
                }
                int.TryParse(this.Page.Request.QueryString["AutoID"], out this.AutoID);
                Rogs_Dough_Area entity = new Rogs_Dough_Area();
                entity.AutoID = AutoID;
                entity.Farea = this.txtFarea.Text.Trim();
                entity.Ftime = DateTime.Now.ToString();
                entity.Fdisplay = this.display.SelectedValue;
                DataTable dt2 = dao.GetAreaById(this.AutoID.ToString());
                if (dt2.Rows.Count > 0)
                {
                    if (dao.EditRogs_Dough_Area(entity))
                        this.ShowMsg("修改成功", false);
                    else
                        this.ShowMsg("修改失败", false);
                }
                else
                {
                    if (dao.AddRogs_Dough_Area(entity))
                        this.ShowMsg("添加成功", false);
                    else
                        this.ShowMsg("添加失败", false);
                }
            }
            catch (SystemException ex)
            {
                this.ShowMsg(ex.Message, false);
            }
        }
    }
}