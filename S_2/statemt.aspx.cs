using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class statemt : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        Session["user"] = TextBox1.Text;
        //Session.Add("user", TextBox1.Text);
        Server.Transfer("getstate.aspx");
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //Response.Cookies["cnm"].Value = TextBox1.Text;

        Response.Cookies["cnm"].Value = DateTime.Now.ToLongTimeString();
        Response.Cookies["cnm"].Expires = DateTime.Now.AddSeconds(30);
       
        //HttpCookie cookie = new HttpCookie("cnm", TextBox1.Text);
        //Response.Cookies.Add(cookie);
    }

    protected void Button3_Click(object sender, EventArgs e)
    {
       //Response.Redirect("getstate.aspx?name=" + TextBox1.Text+"&name1="+TextBox1.Text);
        Response.Redirect("getstate.aspx?name=" + TextBox1.Text + "&dttm=" + DateTime.Now.ToLongTimeString());
    }
}