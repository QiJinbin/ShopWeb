using Hidistro.Entities;
using System.Globalization;
using System.Web.UI.WebControls;

namespace Hidistro.UI.Common.Controls
{
    public class DisplayRadioButtonList : RadioButtonList
    {
        public new int SelectedValue
        {
            get
            {
                return int.Parse(base.SelectedValue, CultureInfo.InvariantCulture);
            }
            set
            {
                ListItemCollection items = base.Items;
                ListItemCollection items2 = base.Items;
                int num = (int)value;
                base.SelectedIndex = items.IndexOf(items2.FindByValue(num.ToString(CultureInfo.InvariantCulture)));
            }
        }

        public DisplayRadioButtonList()
        {
            ListItemCollection items = this.Items;
            int num = 0;
            items.Add(new ListItem("不显示", num.ToString(CultureInfo.InvariantCulture)));
            ListItemCollection items2 = this.Items;
            num = 1;
            items2.Add(new ListItem("显示", num.ToString(CultureInfo.InvariantCulture)));
        }
    }
}
