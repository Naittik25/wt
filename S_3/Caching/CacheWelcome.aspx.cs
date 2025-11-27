using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Caching;

public partial class CacheWelcome : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename='C:\Users\ARCHANA\Documents\Visual Studio 2015\WebSites\WebSite20\App_Data\Database.mdf';Integrated Security=True");

    protected void Page_Load(object sender, EventArgs e)
    {
        // Label1.Text = Cache["nm"].ToString();
        if ((DataSet)Cache["Stud_data"] != null)
        {
            Response.Write("Cache not changed");
            GridView1.DataSource = (DataSet)Cache["Stud_data"];
            GridView1.DataBind();
        }
        else
        {
            Response.Write("Cache changed");
           // con.ConnectionString= ";
            con.Open();
            CacheDependency d = new CacheDependency(@"C:\USERS\ARCHANA\DOCUMENTS\VISUAL STUDIO 2015\WEBSITES\WEBSITE20\APP_DATA\DATABASE.MDF");
            
            string q = "select * from Stud";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataAdapter sda = new SqlDataAdapter(q, con);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            con.Close();

            //Cache.Insert("Stud_data",ds);
            //Cache.Insert("Stud-data",ds,d,)
            Cache.Insert("Stud_data", ds, d, Cache.NoAbsoluteExpiration,TimeSpan.FromSeconds(30));           
            //  Cache.Insert("Stud_data", ds, NULL, DateTime.Now.AddSeconds(30),Cache.NoSlidingExpiration);
          
            GridView1.DataSource = (DataSet)Cache["Stud_data"];
            GridView1.DataBind();
        }
    }
}