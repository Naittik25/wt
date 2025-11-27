using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class cachevarbyparam : System.Web.UI.Page
{
    SqlConnection con;
    protected void Page_Load(object sender, EventArgs e)
    {
        Label1.Text = DateTime.Now.ToString();
         con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True");
        con.Open();
        string s = DropDownList1.SelectedItem.Text;
        //Response.Write(s);
       
            string q = "select * from stud";
            SqlCommand cmd = new SqlCommand(q, con);
            // SqlParameter sp = new SqlParameter("@sem", DropDownList1.SelectedItem.ToString());
            //cmd.Parameters.Add(sp);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        con.Close();
        }

    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        con.Open();
        string s = DropDownList1.SelectedItem.Text;
        //Response.Write(s);
        if (s == "All")
        {
            string q = "select * from stud";
            SqlCommand cmd = new SqlCommand(q, con);
           // SqlParameter sp = new SqlParameter("@sem", DropDownList1.SelectedItem.ToString());
            //cmd.Parameters.Add(sp);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else {
            string q = "select * from stud where Sem = @sem";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlParameter sp = new SqlParameter("@sem", DropDownList1.SelectedItem.ToString());
            cmd.Parameters.Add(sp);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        con.Close();
        
        
    }
}
