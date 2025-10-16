using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ysc34.Admin.NewPage
{
    public partial class Rogs_Dough_OutMemberList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                hidid.Value = this.Page.Request.QueryString["AutoID"];
            }
        }

    }
}