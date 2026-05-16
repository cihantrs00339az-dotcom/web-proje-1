using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using web_proje_1.classes;

namespace web_proje_1
{
    public partial class GirisYap : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGiris_Click(object sender, EventArgs e)
        {
            
            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Open();
            }

            
            string sorgu = "SELECT * FROM Kullanicilar WHERE Email=@p1 AND Sifre=@p2";
            SqlCommand komut = new SqlCommand(sorgu, SqlConnectionClass1.connection);

            
            komut.Parameters.AddWithValue("@p1", txtEposta.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);

            
            SqlDataReader dr = komut.ExecuteReader();

            
            if (dr.Read())
            {
                
                Session["kullanici"] = dr["AdSoyad"].ToString();
                Session["kullaniciId"] = dr["Id"].ToString(); 

                
                string rol = dr["Rol"].ToString();
                Session["Rol"] = rol; 

                dr.Close();
                SqlConnectionClass1.connection.Close();

                
                if (rol == "Koç")
                {
                    Response.Redirect("Panel.aspx");
                }
                else if (rol == "Öğrenci")
                {
                    Response.Redirect("OgrenciPaneli.aspx"); 
                }
            }
            else
            {
                
                Response.Write("<script>alert('Hatalı e-posta veya şifre!');</script>");
            }

            
            
        }
    }
}