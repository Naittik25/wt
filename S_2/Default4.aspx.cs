using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default4 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if(e.Row.RowType == DataControlRowType.DataRow)
        {
            //if(e.Row.Cells[3].Text == "7")
            //{
            //    e.Row.BackColor = System.Drawing.Color.Aqua;
            //}
            if(DataBinder.Eval(e.Row.DataItem,"Sem").ToString() == "7")
            {
                e.Row.BackColor = System.Drawing.Color.Yellow;
            }
        }

    }
}