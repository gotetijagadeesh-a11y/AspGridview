using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AspGridview
{
    public partial class Page : System.Web.UI.Page
    {
        string man = ConfigurationManager.ConnectionStrings["cons"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["id"]!=null)
            {
                btnreg.Text = "Update";
                loadsuser();
            }

        }
        void loadsuser()
        {
            SqlConnection conn=new SqlConnection(man);
            SqlCommand cmd = new SqlCommand("Select * from Register where id=@id", conn);
            cmd.Parameters.AddWithValue("@id=", Request.QueryString["id"]);
            conn.Open();
            SqlDataReader dr= cmd.ExecuteReader();
            if(dr.Read())
            {
                hide1.Value = dr["Id"].ToString();
                txtname.Text = dr["name"].ToString();
                txtpass.Text= dr["password"].ToString();
                txtemail.Text = dr["email"].ToString();
                txtadress.Text= dr["address"].ToString();
                txtpincode.Text = dr["pincode"].ToString();

            }
            
        }
        protected void btnreg_Click(object sender, EventArgs e)
        {
            SqlConnection con=new SqlConnection(man);
            if (string.IsNullOrEmpty(hide1.Value))   // INSERT

            // if(hide1.Value==" ")
            {
                string query = @"Insert into Register(name,password,email,address,pincode)values(@name,@password,@email,@address,@pincode)";
                SqlCommand cmd=new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name",txtname.Text);
                cmd.Parameters.AddWithValue("@password",txtpass.Text);
                cmd.Parameters.AddWithValue("@email",txtemail.Text);
                cmd.Parameters.AddWithValue("@address", txtadress.Text);
                cmd.Parameters.AddWithValue("@pincode",txtpincode.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                labdis.Text = "Register Sucessfully";
            }
            else//update
            {
                SqlCommand cmd= new SqlCommand(@"update Register set name=@name,password=@password,email=@email,address=@address,pincode=@pincode where id=@id",con);
                cmd.Parameters.AddWithValue("@Id",hide1.Value);
                cmd.Parameters.AddWithValue("@name", txtname.Text);
                cmd.Parameters.AddWithValue ("@Password",txtpass.Text);
                cmd.Parameters.AddWithValue("@email",txtemail.Text);
                cmd.Parameters.AddWithValue("@address",txtadress.Text);
                cmd.Parameters.AddWithValue("@pincode",txtpincode.Text );
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                Response.Redirect("Show.aspx");



            }
        }
    }
}