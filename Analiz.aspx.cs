using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using web_proje_1.classes;

namespace web_proje_1
{
    public partial class Analiz : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Giriş yapmamış kişiler giremiyor
            if (Session["kullanici"] == null)
            {
                Response.Redirect("GirisYap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string id = GetOgrenciId();

                // URL'de ve hafızada ID yoksa panele dönüyor
                if (string.IsNullOrEmpty(id))
                {
                    Response.Redirect("Panel.aspx");
                    return;
                }

                //  Öğrenci kontrolüğ: Eğer giren öğrenciyse formları kilitliyor sadece grafikler gözükcek
                if (Session["Rol"] != null && Session["Rol"].ToString() == "Öğrenci")
                {
                    btnAnalizKaydet.Visible = false; 
                    txtYanlisSayisi.Enabled = false; 
                    ddlKonu.Enabled = false;         
                    ddlHataTuru.Enabled = false;     
                    lblAnalizMesaj.Text = "Sadece danışmanınız yeni teşhis girebilir. Aşağıdan gelişiminizi takip edebilirsiniz.";
                    lblAnalizMesaj.ForeColor = System.Drawing.Color.Orange;
                }

                GrafikDoldur();
                GelisimGrafigiDoldur();
            }
        }

        //  hoca ise url'den, oğrenci ise kendi Session cebinden ID'yi çekicek
        private string GetOgrenciId()
        {
            if (Session["Rol"] != null && Session["Rol"].ToString() == "Öğrenci")
            {
                return Session["kullaniciId"] != null ? Session["kullaniciId"].ToString() : "";
            }
            else
            {
                return Request.QueryString["id"];
            }
        }

        protected void btnAnalizKaydet_Click(object sender, EventArgs e)
        {
            string secilenOgrenciId = GetOgrenciId();

            if (string.IsNullOrEmpty(txtYanlisSayisi.Text))
            {
                lblAnalizMesaj.Text = "Lütfen yanlış sayısını girin!";
                lblAnalizMesaj.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Open();
            }

            string sorgu = "INSERT INTO DenemeAnalizleri (OgrenciId, Konu, HataTuru, YanlisSayisi, Tarih) VALUES (@p1, @p2, @p3, @p4, @p5)";
            SqlCommand komut = new SqlCommand(sorgu, SqlConnectionClass1.connection);
            komut.Parameters.AddWithValue("@p1", secilenOgrenciId);
            komut.Parameters.AddWithValue("@p2", ddlKonu.SelectedValue);
            komut.Parameters.AddWithValue("@p3", ddlHataTuru.SelectedValue);
            komut.Parameters.AddWithValue("@p4", txtYanlisSayisi.Text);
            komut.Parameters.AddWithValue("@p5", DateTime.Now);

            komut.ExecuteNonQuery();
            SqlConnectionClass1.connection.Close();

            txtYanlisSayisi.Text = "";
            lblAnalizMesaj.Text = "Teşhis başarıyla kaydedildi!";
            lblAnalizMesaj.ForeColor = System.Drawing.Color.Green;

            GrafikDoldur();
            GelisimGrafigiDoldur();
        }

        private void GrafikDoldur()
        {
            string secilenOgrenciId = GetOgrenciId();
            if (string.IsNullOrEmpty(secilenOgrenciId)) return;

            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                SqlConnectionClass1.connection.Open();

            string sorgu = @"SELECT HataTuru, SUM(YanlisSayisi) AS Toplam 
                            FROM DenemeAnalizleri 
                            WHERE OgrenciId = @p1 
                            GROUP BY HataTuru";
            SqlCommand komut = new SqlCommand(sorgu, SqlConnectionClass1.connection);
            komut.Parameters.AddWithValue("@p1", secilenOgrenciId);
            SqlDataReader dr = komut.ExecuteReader();

            ChartHataAnalizi.Series["Series1"].Points.Clear();
            ChartHataAnalizi.Legends.Clear();
            ChartHataAnalizi.Legends.Add("Legend1");

            while (dr.Read())
            {
                int pIdx = ChartHataAnalizi.Series["Series1"].Points.AddXY(dr["HataTuru"].ToString(), dr["Toplam"]);
                ChartHataAnalizi.Series["Series1"].Points[pIdx].LegendText = dr["HataTuru"].ToString();
            }
            dr.Close();

            string sorguKonu = @"SELECT Konu, SUM(YanlisSayisi) AS Toplam 
                         FROM DenemeAnalizleri 
                         WHERE OgrenciId = @p1 
                         GROUP BY Konu";

            SqlCommand komutKonu = new SqlCommand(sorguKonu, SqlConnectionClass1.connection);
            komutKonu.Parameters.AddWithValue("@p1", secilenOgrenciId);
            SqlDataReader drKonu = komutKonu.ExecuteReader();

            ChartKonu.Series["Series1"].Points.Clear();

            while (drKonu.Read())
            {
                
                int pIdx = ChartKonu.Series["Series1"].Points.AddXY(drKonu["Konu"].ToString(), drKonu["Toplam"]);
                ChartKonu.Series["Series1"].Points[pIdx].LegendText = drKonu["Konu"].ToString();
            }
            drKonu.Close();

            SqlConnectionClass1.connection.Close();



        }

        private void GelisimGrafigiDoldur()
        {
            string secilenOgrenciId = GetOgrenciId();
            if (string.IsNullOrEmpty(secilenOgrenciId)) return;

            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                SqlConnectionClass1.connection.Open();

            string sorgu = @"SELECT CONVERT(date, Tarih) as Gun, SUM(YanlisSayisi) as GunlukToplam 
                            FROM DenemeAnalizleri 
                            WHERE OgrenciId = @p1 
                            GROUP BY CONVERT(date, Tarih) 
                            ORDER BY Gun ASC";
            SqlCommand komut = new SqlCommand(sorgu, SqlConnectionClass1.connection);
            komut.Parameters.AddWithValue("@p1", secilenOgrenciId);
            SqlDataReader dr = komut.ExecuteReader();

            ChartGelisim.Series["Series1"].Points.Clear();
            while (dr.Read())
            {
                DateTime tarih = Convert.ToDateTime(dr["Gun"]);
                ChartGelisim.Series["Series1"].Points.AddXY(tarih.ToShortDateString(), dr["GunlukToplam"]);
            }
            dr.Close();
            SqlConnectionClass1.connection.Close();
        }
    }
}

