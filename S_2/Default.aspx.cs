using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

public partial class _Default : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }
    public void disp()
    {
        using (SqlConnection cn = new SqlConnection(cs))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "select * from Stud";
            cmd.Connection = cn;
            //cn.Open();
            //SqlDataReader sdr;
            //sdr = cmd.ExecuteReader();
            DataSet ds = new DataSet();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(ds);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        // string cs = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename='|DataDirectory|\\Univ.mdf';Integrated Security=True";

        using (SqlConnection cn = new SqlConnection(cs))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "select * from Stud ; select * from Dept"; 
            cmd.Connection = cn;
            cn.Open();
            using (SqlDataReader sdr = cmd.ExecuteReader())
            {
                while (sdr.Read())
                {
                    GridView1.DataSource = sdr;
                    GridView1.DataBind();
                }
            }
            using (SqlDataReader sdr = cmd.ExecuteReader())
            {
                while (sdr.NextResult())
                {
                    GridView2.DataSource = sdr;
                    GridView2.DataBind();
                }
            }
        }     
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        using (SqlConnection cn = new SqlConnection(cs))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "insert into Stud values('"+TextBox1.Text+"','"+TextBox2.Text+"','"+TextBox3.Text+"') ";
            cmd.Connection = cn;
              
            cn.Open();
            int n = cmd.ExecuteNonQuery();
            if (n == 0)
                Response.Write("Insert Error");
            else
                disp();
               // Response.Write("Success");
           
        }
    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        using (SqlConnection cn = new SqlConnection(cs))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "update Stud set Name='John' where Id=600 ";
            //cmd.CommandText = "update Stud set Name='John' where Id='"+TextBox1.Text+"' ";
            cmd.Connection = cn;

            cn.Open();
            int n = cmd.ExecuteNonQuery();
            if (n == 0)
                Response.Write("Update Error");
            else
                disp();
            // Response.Write("Success");

        }
    }
}