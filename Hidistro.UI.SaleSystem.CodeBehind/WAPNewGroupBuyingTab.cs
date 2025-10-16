namespace Hidistro.UI.SaleSystem.CodeBehind
{
    using Hidistro.Context;
    using Hidistro.Core;
    using Hidistro.Entities.Orders;
    using Hidistro.SaleSystem.NewTwoDev;
    using Hidistro.UI.Common.Controls;
    using System;
    using System.Data;
    using System.Web.UI.HtmlControls;
    using System.Web.UI.WebControls;

    public class WAPNewGroupBuyingTab : WAPTemplatedWebControl
    {
        private Repeater rptGroupBuyArea;
        private Repeater rptGroupBuyInfo;
        private HtmlInputHidden hidHasCoupon;

        protected override void AttachChildControls()
        {
            this.hidHasCoupon = (HtmlInputHidden) this.FindControl("hidHasCoupon");
            string areaID = string.Empty;
            DataTable areaList = BizProjcess.GetAreaList();
            OrderQuery query = new OrderQuery();
            if (HiContext.Current.UserId > 0)
            {
                if (areaList.Rows.Count > 0)
                {
                    areaID = areaList.Rows[0]["AutoID"].ToString();
                }
                if (!string.IsNullOrEmpty(this.Page.Request.QueryString["Type"]))
                {
                    areaID = this.Page.Request.QueryString["Type"].ToString();
                }
                this.rptGroupBuyArea = (Repeater) this.FindControl("rptGroupBuyArea");
                this.rptGroupBuyArea.DataSource = areaList;
                this.rptGroupBuyArea.DataBind();
                DataTable groupBuyListByAreaID = BizProjcess.GetGroupBuyListByAreaID(areaID);
                groupBuyListByAreaID.Columns.Add("statusimg");
                groupBuyListByAreaID.Columns.Add("describe");
                foreach (DataRow row in groupBuyListByAreaID.Rows)
                {
                    int autoID = row["AutoID"].ToString().ToInt(0);
                    string str2 = string.Empty;
                    DataTable groupBuyDescribeByID = BizProjcess.GetGroupBuyDescribeByID(autoID);
                    string str3 = row["Fstate"].ToString();
                    row["statusimg"] = (str3 == "0") ? "/Templates/common/images/newtwodev/wait.png" : ((str3 == "1") ? "/Templates/common/images/newtwodev/begin.png" : ((str3 == "2") ? "/Templates/common/images/newtwodev/full.png" : ((str3 == "3") ? "/Templates/common/images/newtwodev/pause.png" : ((str3 == "4") ? "/Templates/common/images/newtwodev/end.png" : "/Templates/common/images/newtwodev/wait.png"))));
                    foreach (DataRow row2 in groupBuyDescribeByID.Rows)
                    {
                        DateTime time;
                        DateTime time2;
                        bool flag4 = DateTime.TryParse(row2["FBegin"].ToString(), out time);
                        bool flag5 = DateTime.TryParse(row2["FEnd"].ToString(), out time2);
                        if (flag4 & flag5)
                        {
                            string[] textArray1 = new string[] { "从", time.ToString("HH:mm"), "至", time2.ToString("HH:mm"), "<br>" };
                            str2 = str2 + string.Concat(textArray1);
                        }
                    }
                    row["describe"] = str2;
                }
                this.rptGroupBuyInfo = (Repeater) this.FindControl("rptGroupBuyInfo");
                this.rptGroupBuyInfo.DataSource = groupBuyListByAreaID;
                this.rptGroupBuyInfo.DataBind();
            }
        }

        protected override void OnInit(EventArgs e)
        {
            if (ReferenceEquals(this.SkinName, null))
            {
                this.SkinName = "skin-NewGroupBuyTab.html";
            }
            base.OnInit(e);
        }
    }
}
