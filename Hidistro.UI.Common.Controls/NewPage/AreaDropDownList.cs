using Hidistro.Core;
using Hidistro.Entities.Members;
using Hidistro.SaleSystem.Members;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Data;
using Hidistro.SaleSystem.NewTwoDev;

namespace Hidistro.UI.Common.Controls
{
    public class AreaDropDownList : DropDownList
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
            DataTable dt = BizProjcess.GetAreaList();
            IList<MemberGradeInfo> memberGrades = MemberHelper.GetMemberGrades();
            foreach (DataRow dr in dt.Rows)
            {
                this.Items.Add(new ListItem(Globals.HtmlDecode(dr["Farea"].ToString()), dr["AutoID"].ToString()));
            }
        }
    }
}
