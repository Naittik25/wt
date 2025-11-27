using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class WelCache : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Cache["nm"] != null)
        {
            Label1.Text = "Welcome " + Cache["nm"].ToString();
            Response.Write("Name is cached");
            //GridView1.DataSource = (DataSet)Cache["Stud_data"];
            //GridView1.DataBind();

        }
        else
        {
            Label1.Text = "Cache not generated";
        }

    }


}




//if (Cache["nm"] != null)
//        {
//            Label1.Text = "Welcome : " + Cache["nm"].ToString();
//GridView1.DataSource = (DataSet)Cache["Stud_data"];
//            GridView1.DataBind();
//        }
//        else
//            Label1.Text = "no cache generated";