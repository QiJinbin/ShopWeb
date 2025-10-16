using Hidistro.Core;
using Hidistro.Entities.Members;
using Hidistro.SaleSystem.Members;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Data;
using Hidistro.SaleSystem.NewTwoDev;

/// <summary>
/// 计划下拉列表
/// </summary>
namespace Hidistro.UI.Common.Controls
{
    public class PlanDropDownList : DropDownList
    {
        private bool allowNull = true;

        private string nullToDisplay = "";

        public bool AllowNull
        {
            get
            {
                return this.allowNull;
            }
            set
            {
                this.allowNull = value;
            }
        }

        public string NullToDisplay
        {
            get
            {
                return this.nullToDisplay;
            }
            set
            {
                this.nullToDisplay = value;
            }
        }

        public new int? SelectedValue
        {
            get
            {
                if (string.IsNullOrEmpty(base.SelectedValue))
                {
                    return null;
                }
                return int.Parse(base.SelectedValue, CultureInfo.InvariantCulture);
            }
            set
            {
                if (value.HasValue)
                {
                    base.SelectedIndex = base.Items.IndexOf(base.Items.FindByValue(value.Value.ToString(CultureInfo.InvariantCulture)));
                }
            }
        }

        public override void DataBind()
        {
            this.Items.Clear();
            if (this.AllowNull)
            {
                base.Items.Add(new ListItem(this.NullToDisplay, string.Empty));
            }
            DataTable dt = new DataTable();
            dt.Columns.Add("id");
            dt.Columns.Add("value");
            DataRow dr = dt.NewRow();
            dr["id"] = "1";
            dr["value"] = "全部核定";
            dt.Rows.Add(dr);
            dr = dt.NewRow();
            dr["id"] = "2";
            dr["value"] = "其它比例";
            dt.Rows.Add(dr);
            dr = dt.NewRow();
            dr["id"] = "3";
            dr["value"] = "其它方式";
            dt.Rows.Add(dr);

            foreach (DataRow dr2 in dt.Rows)
            {
                this.Items.Add(new ListItem(Globals.HtmlDecode(dr2["value"].ToString()), dr2["id"].ToString()));
            }
        }
    }
}
