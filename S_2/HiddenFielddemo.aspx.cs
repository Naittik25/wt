using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HiddenFielddemo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HiddenField1.Value = "Hello from hidden field";
        Label lb = new Label();
        lb.Text = HiddenField1.Value;
        PlaceHolder1.Controls.Add(lb);


    }
}