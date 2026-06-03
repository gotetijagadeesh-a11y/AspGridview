using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AspGridview
{
    public partial class Show : System.Web.UI.Page
    {
        string man = ConfigurationManager.ConnectionStrings["cons"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loads();
            }
        }
        void loads()
        {
            SqlConnection conn = new SqlConnection(man);
            SqlDataAdapter adp=new SqlDataAdapter("Select * from Register",conn);
            DataTable dt= new DataTable();
            adp.Fill(dt);
            grid1.DataSource = dt;
            grid1.DataBind();
            
        }
    }
}