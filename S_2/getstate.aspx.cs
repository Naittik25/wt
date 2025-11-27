using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class getstate : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Label2.Text = DateTime.Now.ToLongTimeString();
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        if (Session["user"] != null)
        {
            Label1.Text = Session["user"].ToString();
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        Label1.Text = "";
        if(Request.Cookies["cnm"]!=null)
        {
            Label1.Text = Request.Cookies["cnm"].Value;
        }

    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        Label1.Text = "";
        if (Request.QueryString["name"] != null)
        {
            Label1.Text = Request.QueryString["name"].ToString();
        }
    }
}