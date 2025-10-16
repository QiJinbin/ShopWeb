using Hidistro.Entities;
using System.Globalization;
using System.Web.UI.WebControls;

namespace Hidistro.UI.Common.Controls
{
    public class StateRadioButtonList : RadioButtonList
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

        public StateRadioButtonList()
        {
            ListItemCollection items = this.Items;
            int num = 0;
            items.Add(new ListItem("待开", num.ToString(CultureInfo.InvariantCulture)));
            ListItemCollection items2 = this.Items;
            num = 1;
            items2.Add(new ListItem("抢购", num.ToString(CultureInfo.InvariantCulture)));
            //ListItemCollection items3 = this.Items;
            //num = 2;
            //items3.Add(new ListItem("已满", num.ToString(CultureInfo.InvariantCulture)));
            //ListItemCollection items4 = this.Items;
            //num = 3;
            //items4.Add(new ListItem("暂停", num.ToString(CultureInfo.InvariantCulture)));
            ListItemCollection items5 = this.Items;
            num = 4;
            items5.Add(new ListItem("完成", num.ToString(CultureInfo.InvariantCulture)));
        }
    }
}
