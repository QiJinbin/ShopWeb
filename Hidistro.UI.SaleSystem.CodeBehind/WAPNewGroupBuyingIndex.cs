namespace Hidistro.UI.SaleSystem.CodeBehind
{
    using Hidistro.Context;
    using Hidistro.Entities.Orders;
    using Hidistro.SaleSystem.NewTwoDev;
    using Hidistro.UI.Common.Controls;
    using System;
    using System.Data;
    using System.Web.UI.HtmlControls;
    using System.Web.UI.WebControls;

    public class WAPNewGroupBuyingIndex : WAPTemplatedWebControl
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
                foreach (DataRow row in groupBuyListByAreaID.Rows)
                {
                    string str2 = row["Fstate"].ToString();
                    row["statusimg"] = (str2 == "0") ? "/Templates/common/images/newtwodev/wait.png" : ((str2 == "1") ? "/Templates/common/images/newtwodev/begin.png" : ((str2 == "2") ? "/Templates/common/images/newtwodev/full.png" : ((str2 == "3") ? "/Templates/common/images/newtwodev/pause.png" : ((str2 == "4") ? "/Templates/common/images/newtwodev/end.png" : "/Templates/common/images/newtwodev/wait.png"))));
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
                this.SkinName = "skin-NewGroupBuyIndex.html";
            }
            base.OnInit(e);
        }
    }
}
