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
    public partial class Kayit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        protected void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Open();
            }

            
            string sorgu = "INSERT INTO Kullanicilar (AdSoyad, Email, Sifre, Rol) VALUES (@p1, @p2, @p3, @p4)";
            SqlCommand komut = new SqlCommand(sorgu, SqlConnectionClass1.connection);

            
            komut.Parameters.AddWithValue("@p1", txtAdSoyad.Text);
            komut.Parameters.AddWithValue("@p2", txtEmail.Text);
            komut.Parameters.AddWithValue("@p3", txtSifre.Text);
            komut.Parameters.AddWithValue("@p4", ddlRol.SelectedValue); 

            komut.ExecuteNonQuery(); 

            lblMesaj.ForeColor = System.Drawing.Color.Green;
            lblMesaj.Text = "Kayıt Başarılı! Giriş yapabilirsiniz.";

            SqlConnectionClass1.connection.Close();
        }
    }
}