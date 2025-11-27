using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Sessdemo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (ViewState["cnt"] == null)
            { ViewState["cnt"] = 0; }
        }
        TextBox1.Text = ViewState["cnt"].ToString();

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        int cntr = int.Parse(ViewState["cnt"].ToString()) + 1;
        TextBox1.Text = cntr.ToString();
        ViewState["cnt"] = cntr;
    }
}