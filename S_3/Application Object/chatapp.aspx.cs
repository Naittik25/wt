using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class chatapp : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        TextBox1.Text = (string)Application["chat"]+ "\n";
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        Application.Lock();
        TextBox1.Text = "";
        Session["usr"] = TextBox2.Text;
        if (Session["usr"] != null)
        {
            string msg = Session["usr"].ToString() + " : " + TextBox3.Text + "\n";
            Application["chat"] = Application["chat"] + msg;
            TextBox1.Text += (string)Application["chat"] + "\n";
            TextBox3.Text = null;
            TextBox1.Focus();
        }
        Application.UnLock();
    }


    protected void Button2_Click(object sender, EventArgs e)
    {
        TextBox1.Text = "";
        TextBox2.Text = "";
        TextBox3.Text = "";
        Application.Lock();
        Application["chat"] = "";
        Application.UnLock();
        Session.Remove("usr");
    }

   
}