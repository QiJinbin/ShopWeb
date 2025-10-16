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
using System.Configuration;

namespace Hidistro.UI.Web.Admin.NewPage
{
    public class RogsDoughEdit : AdminPage
    {
        private int AutoID=0;
        private string strtime1_s = "";//第一时段开始时间
        private string strtime1_e = "";//第一时段结束时间
        private string strtime2_s = "";//第二时段开始时间
        private string strtime2_e = "";//第二时段结束时间
        private string strtime3_s = "";//第三时段开始时间
        private string strtime3_e = "";//第三时段结束时间
        private string strInitDate = ConfigurationManager.AppSettings["initdate"];//上架时间
        protected AreaDropDownList drpArea;

        protected DisplayRadioButtonList display;

        protected StateRadioButtonList state;

        protected TextBox txtPageType;

        protected TextBox txtFamount;

        protected TextBox txtFupamount;

        protected TextBox txtFperiod;

        protected TextBox txtpaytime1;
        protected TextBox txtpaytime2;
        protected TextBox txtpaytime3;
        //protected TextBox txtFstartTime;

        //protected TextBox txtFendTime;

        protected TextBox txtFtime;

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
            if (!int.TryParse(this.Page.Request.QueryString["AutoID"], out this.AutoID))
            {
                this.txtFtime.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtPageType.Text = "add";
                this.display.SelectedValue = 1;
                this.state.SelectedValue = 0;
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
            DataTable dt = BizProjcess.GetGroupBuyByID(this.AutoID);
            if (dt.Rows.Count == 0)
            {
                base.GotoResourceNotFound();
            }
            else
            {
                this.drpArea.SelectedValue = Convert.ToInt32(dt.Rows[0]["Farea"].ToString());
                this.state.SelectedValue = Convert.ToInt32(dt.Rows[0]["Fstate"].ToString());
                this.display.SelectedValue = Convert.ToInt32(dt.Rows[0]["Fdisplay"].ToString());
                //this.txtFstartTime.Text = dt.Rows[0]["FstartTime"].ToString();
                //this.txtFendTime.Text = dt.Rows[0]["FendTime"].ToString();
                this.txtFtime.Text = dt.Rows[0]["Ftime"].ToString();
                this.txtFamount.Text = dt.Rows[0]["Famount"].ToString();
                this.txtFperiod.Text = dt.Rows[0]["Fperiod"].ToString();
                this.txtFupamount.Text = dt.Rows[0]["Fupamount"].ToString();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSubmitMemberRanks_Click(object sender, EventArgs e)
        {
            //期数
            DateTime end = Convert.ToDateTime(this.txtFtime.Text.Trim());
            DateTime start = Convert.ToDateTime(strInitDate);
            TimeSpan sp = end.Subtract(start);
            int days = sp.Days;
            txtFperiod.Text = days.ToString();

            //交易时段
            List<Rogs_Dough_Describe> list = new List<Rogs_Dough_Describe>();
            string text = string.Empty;
            try
            {
                if (this.txtFtime.Text.Trim().Equals(""))
                {
                    this.ShowMsg("开团时间不能为空", false);
                    return;
                }
                if (this.txtFamount.Text.Trim().Equals(""))
                {
                    this.ShowMsg("总金额时间不能为空", false);
                    return;
                }
                if (this.txtFperiod.Text.Trim().Equals(""))
                {
                    this.ShowMsg("期数时间不能为空", false);
                    return;
                }
                if (this.txtFupamount.Text.Trim().Equals(""))
                {
                    this.ShowMsg("入金上限时间不能为空", false);
                    return;
                }
                if(this.txtpaytime1.Text.Trim().Equals(""))
                {
                    this.ShowMsg("第一交易时段不能为空", false);
                    return;
                }
                else
                {
                    try
                    {
                        DateTime.Parse(this.txtpaytime1.Text.Trim()).ToShortTimeString();
                        strtime1_s = this.txtFtime.Text.Trim() + " " + DateTime.Parse(this.txtpaytime1.Text.Trim()).ToShortTimeString();
                        strtime1_e = DateTime.Parse(strtime1_s).AddMinutes(10).ToString();
                        Rogs_Dough_Describe entity2 = new Rogs_Dough_Describe();
                        entity2.FBegin = DateTime.Parse(strtime1_s);
                        entity2.FEnd = DateTime.Parse(strtime1_e);
                        entity2.FSeq = 1;
                        list.Add(entity2);
                    }
                    catch
                    {
                        this.ShowMsg("第一交易时段格式不正确", false);
                        return;
                    }
                }
                if (this.txtpaytime2.Text.Trim().Equals(""))
                {
                    this.ShowMsg("第二交易时段不能为空", false);
                    return;
                }
                else
                {
                    try
                    {
                        DateTime.Parse(this.txtpaytime2.Text.Trim()).ToShortTimeString();
                        strtime2_s = this.txtFtime.Text.Trim() + " " + DateTime.Parse(this.txtpaytime2.Text.Trim()).ToShortTimeString();
                        strtime2_e = DateTime.Parse(strtime2_s).AddMinutes(10).ToString();
                        Rogs_Dough_Describe entity2 = new Rogs_Dough_Describe();
                        entity2.FBegin = DateTime.Parse(strtime2_s);
                        entity2.FEnd = DateTime.Parse(strtime2_e);
                        entity2.FSeq = 2;
                        list.Add(entity2);
                    }
                    catch
                    {
                        this.ShowMsg("第二交易时段格式不正确", false);
                        return;
                    }
                }
                if (this.txtpaytime3.Text.Trim().Equals(""))
                {
                    this.ShowMsg("第三交易时段不能为空", false);
                    return;
                }
                else
                {
                    try
                    {
                        DateTime.Parse(this.txtpaytime3.Text.Trim()).ToShortTimeString();
                        strtime3_s = this.txtFtime.Text.Trim() + " " + DateTime.Parse(this.txtpaytime3.Text.Trim()).ToShortTimeString();
                        strtime3_e = DateTime.Parse(strtime3_s).AddMinutes(10).ToString();
                        Rogs_Dough_Describe entity2 = new Rogs_Dough_Describe();
                        entity2.FBegin = DateTime.Parse(strtime3_s);
                        entity2.FEnd = DateTime.Parse(strtime3_e);
                        entity2.FSeq = 3;
                        list.Add(entity2);
                    }
                    catch
                    {
                        this.ShowMsg("第三交易时段格式不正确", false);
                        return;
                    }
                }


                int.TryParse(this.Page.Request.QueryString["AutoID"], out this.AutoID);
                Rogs_Dough entity = new Rogs_Dough();
                entity.AutoID = AutoID;
                entity.Farea = Convert.ToInt32(this.drpArea.SelectedValue);
                //entity.FstartTime = DateTime.Parse(this.txtFstartTime.Text.Trim());
                //entity.FendTime = DateTime.Parse(this.txtFendTime.Text.Trim());
                entity.Ftime = this.txtFtime.Text.Trim();
                entity.Famount = Convert.ToInt32(this.txtFamount.Text.Trim());
                entity.Fupamount = Convert.ToInt32(this.txtFupamount.Text.Trim());
                entity.Fperiod = Convert.ToInt32(this.txtFperiod.Text.Trim());
                entity.Fstate = this.state.SelectedValue;
                entity.Fdisplay = this.display.SelectedValue;
                DataTable dt = BizProjcess.GetGroupBuyByID(this.AutoID);
                //if (dt.Rows.Count > 0)
                //{
                //    if (BizProjcess.EditRogsDough(entity,list))
                //        this.ShowMsg("修改成功", false);
                //    else
                //        this.ShowMsg("修改失败", false);
                //}
                //else
                //{
                //    if (BizProjcess.AddRogsDough(entity,list))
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
