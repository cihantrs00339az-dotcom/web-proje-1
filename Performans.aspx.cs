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
    public partial class Performans : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] != null && Session["Rol"].ToString() == "Öğrenci")
            {
                Response.Redirect("OgrenciPaneli.aspx");
                return; 
            }

            if (!IsPostBack)
            {
                string id = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(id))
                {
                    if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                    {
                        SqlConnectionClass1.connection.Open();
                    }

                    
                    SqlCommand komut = new SqlCommand("SELECT AdSoyad FROM Kullanicilar WHERE Id=@p1", SqlConnectionClass1.connection);
                    komut.Parameters.AddWithValue("@p1", id);
                    SqlDataReader dr = komut.ExecuteReader();

                    if (dr.Read())
                    {
                        LabelOgrenciAd.Text = dr["AdSoyad"].ToString() + " - Performans Takip Paneli";
                    }
                    dr.Close();
                    SqlConnectionClass1.connection.Close();
                }
            }
        }

        protected void ButtonIlet_Click(object sender, EventArgs e)
        {
            string id = Request.QueryString["id"];
            if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(TextBoxGorev.Text))
            {
                if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                {
                    SqlConnectionClass1.connection.Open();
                }

                
                SqlCommand komutEkle = new SqlCommand("INSERT INTO Gorevler (OgrenciId, GorevMetni, Tarih, Durum) VALUES (@p1, @p2, @p3, @p4)", SqlConnectionClass1.connection);
                komutEkle.Parameters.AddWithValue("@p1", id);
                komutEkle.Parameters.AddWithValue("@p2", TextBoxGorev.Text);
                komutEkle.Parameters.AddWithValue("@p3", DateTime.Now);
                komutEkle.Parameters.AddWithValue("@p4", "Bekliyor"); 

                komutEkle.ExecuteNonQuery();
                SqlConnectionClass1.connection.Close();

                LabelDurum.Text = "Görev başarıyla iletildi!";
                LabelDurum.ForeColor = System.Drawing.Color.Green;
                TextBoxGorev.Text = ""; 
            }
            else
            {
                LabelDurum.Text = "Lütfen bir görev yazın!";
                LabelDurum.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}

    
