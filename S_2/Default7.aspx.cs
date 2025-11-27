using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default7 : System.Web.UI.Page
{
    public void disp()
    {
        using (DataClasses2DataContext ctx = new DataClasses2DataContext())
        {
            var res = from a in ctx.Studs
                      select a;
                      //join b in ctx.Depts
                      //on a.Dept equals b.Id
                      //where b.Name == "IT"
                      //select new {SName = a.Name, Dept = b.Name };
            GridView1.DataSource = res;
            GridView1.DataBind();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        disp();
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        disp();
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        using (DataClasses2DataContext ctx = new DataClasses2DataContext())
        {
            Stud s = new Stud();
            s.Id = Convert.ToInt16( TextBox1.Text);
            s.Name = Convert.ToString(TextBox2.Text);
            s.Sem = Convert.ToInt16(TextBox3.Text);
            s.Dept = Convert.ToInt16(TextBox4.Text);
            ctx.Studs.InsertOnSubmit(s);
            ctx.SubmitChanges();

        }
    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        using (DataClasses2DataContext ctx = new DataClasses2DataContext())
        {
           Stud s =  ctx.Studs.SingleOrDefault(x => x.Id == Convert.ToInt16( TextBox1.Text));
            s.Name = "Tina";
            ctx.SubmitChanges();
        }
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        using (DataClasses2DataContext ctx = new DataClasses2DataContext())
        {
            Stud s = ctx.Studs.SingleOrDefault(x => x.Id == Convert.ToInt16(TextBox1.Text));
            ctx.Studs.DeleteOnSubmit(s);
            ctx.SubmitChanges();
        }
    }
}