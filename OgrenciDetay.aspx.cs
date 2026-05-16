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
    public partial class OgrenciDetay : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


            // Adres çubuğundaki ?id=... kısmını okuyoruz
            string gelenId = Request.QueryString["id"];

            if (string.IsNullOrEmpty(gelenId))
            {
                Response.Redirect("Panel.aspx"); // ID yoksa sessizce Panele geri gönder
                return; // Kodun aşağı inip 32. satırda patlamasını engeller
            }

            if (!IsPostBack)
            {
                // 1. Kapıyı açıyoruz
                if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                {
                    SqlConnectionClass1.connection.Open();
                }

                // 2. Sorguyu hazırlıyoruz
                SqlCommand komut = new SqlCommand("SELECT AdSoyad FROM Kullanicilar WHERE Id=@p1", SqlConnectionClass1.connection);
                komut.Parameters.AddWithValue("@p1", gelenId);

                // 3. Okuyucuyu çalıştırıyoruz
                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    Label1.Text = dr["AdSoyad"].ToString() + " - Performans Takip Paneli";
                }
                GelisimGrafigiDoldur();

                // 4. İşim bitti, kapıları kapatıyorum
                dr.Close();


                SqlCommand komutGorev = new SqlCommand("SELECT GorevId, GorevMetni, Tarih, Durum FROM Gorevler WHERE OgrenciId=@p1", SqlConnectionClass1.connection);
                komutGorev.Parameters.AddWithValue("@p1", gelenId);
                // 55. satırdan hemen önce ekle:
                if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed) 
                {
                    SqlConnectionClass1.connection.Open();
                }

                // Şimdi senin hata veren satırın çalışabilir:
                SqlDataReader drGorev = komutGorev.ExecuteReader();

                
                
                drGorev.Close();
                SqlConnectionClass1.connection.Close();



            }



        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string ogrenciId = Request.QueryString["id"];
            string odevMesaji = TextBox1.Text; // Senin yazdığın oran-orantı ödevi

            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Open();
            }

            // Ödevi kaydeden SQL komutu
            SqlCommand komut = new SqlCommand("INSERT INTO Gorevler (OgrenciId, GorevMetni) VALUES (@p1, @p2)", SqlConnectionClass1.connection);
            komut.Parameters.AddWithValue("@p1", ogrenciId);
            komut.Parameters.AddWithValue("@p2", odevMesaji);

            komut.ExecuteNonQuery();
            SqlConnectionClass1.connection.Close();

            // Başarı mesajı
            Response.Write("<script>alert('Matematik görevi başarıyla atandı!');</script>");
            TextBox1.Text = "";
        }

        

        protected void btnAnalizKaydet_Click(object sender, EventArgs e)
        {
            // 1. O anki öğrencinin ID'sini alıyoruz (Linkten geldiğini varsayıyorum)
            string secilenOgrenciId = Request.QueryString["id"];

            // 2. Yanlış sayısı boş bırakılmış mı kontrolü
            if (string.IsNullOrEmpty(txtYanlisSayisi.Text))
            {
                lblAnalizMesaj.Text = "Lütfen yanlış/boş sayısını girin!";
                lblAnalizMesaj.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // 3. Veritabanı bağlantısını açıyoruz
            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Open();
            }

            // 4. Senin tablonun birebir sütun isimleriyle INSERT işlemi
            string sorgu = "INSERT INTO DenemeAnalizleri (OgrenciId, Konu, HataTuru, YanlisSayisi, Tarih) VALUES (@p1, @p2, @p3, @p4, @p5)";
            SqlCommand komut = new SqlCommand(sorgu, SqlConnectionClass1.connection);

            komut.Parameters.AddWithValue("@p1", secilenOgrenciId);
            komut.Parameters.AddWithValue("@p2", ddlKonu.SelectedValue);
            komut.Parameters.AddWithValue("@p3", ddlHataTuru.SelectedValue);
            komut.Parameters.AddWithValue("@p4", txtYanlisSayisi.Text);
            komut.Parameters.AddWithValue("@p5", DateTime.Now); // O anki tarih ve saati otomatik atar

            komut.ExecuteNonQuery();
            SqlConnectionClass1.connection.Close();

            // 5. İşlem başarılıysa kutuyu temizle ve yeşil mesaj ver
            txtYanlisSayisi.Text = "";
            lblAnalizMesaj.Text = "Teşhis başarıyla kaydedildi!";
            lblAnalizMesaj.ForeColor = System.Drawing.Color.Green;
            GrafikDoldur();
            GelisimGrafigiDoldur();
        }


        private void GrafikDoldur()
        {
            ChartHataAnalizi.Titles.Clear(); // Önceki başlıkları temizle
            ChartHataAnalizi.Titles.Add("Hata Türü Dağılımı");
            ChartHataAnalizi.Titles[0].Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            if (SqlConnectionClass1.connection.State != System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Close(); // Önce bir her ihtimale karşı kapatalım
            }
            SqlConnectionClass1.connection.Open(); // Sonra temiz bir sayfa açalım
            string secilenOgrenciId = Request.QueryString["id"];
            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Open();
            }

            string sorgu = @"SELECT HataTuru, SUM(YanlisSayisi) AS Toplam 
                    FROM DenemeAnalizleri 
                    WHERE OgrenciId = @p1 
                    GROUP BY HataTuru";

            SqlCommand komut = new SqlCommand(sorgu, SqlConnectionClass1.connection);
            komut.Parameters.AddWithValue("@p1", secilenOgrenciId);
            SqlDataReader dr = komut.ExecuteReader();

            ChartHataAnalizi.Series["Series1"].Points.Clear();
            ChartHataAnalizi.Legends.Clear(); // Önce eskileri temizleyelim
            ChartHataAnalizi.Legends.Add("Legend1"); // Yeni açıklama kutusu ekle
            while (dr.Read())
            {
                int noktaIndex = ChartHataAnalizi.Series["Series1"].Points.AddXY(dr["HataTuru"].ToString(), dr["Toplam"]);
                ChartHataAnalizi.Series["Series1"].Points[noktaIndex].LegendText = dr["HataTuru"].ToString() + " (#VALY)";
            }
            dr.Close();
            SqlConnectionClass1.connection.Close();
            ChartHataAnalizi.Series["Series1"].Label = "#PERCENT{P1}"; // Yüzdelik gösterir
            ChartHataAnalizi.Series["Series1"].ToolTip = "#VALX: #VALY Adet"; // Mouse ile üzerine gelince detay gösterir

        }
        private void GelisimGrafigiDoldur()
        {
            ChartGelisim.Titles.Clear();
            ChartGelisim.Titles.Add("Hata Gelişim Grafiği");
            ChartGelisim.Titles[0].Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);

            // X ve Y eksenlerine isim veriyoruz
            ChartGelisim.ChartAreas[0].AxisX.Title = "Tarih";
            ChartGelisim.ChartAreas[0].AxisY.Title = "Toplam Yanlış Sayısı";

            // Çizginin üzerine değerleri yazdır (Kaç yanlış yapıldığı noktada görünsün)
            ChartGelisim.Series["Series1"].IsValueShownAsLabel = true;
            if (SqlConnectionClass1.connection.State != System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Close(); // Önce bir her ihtimale karşı kapatalım
            }
            SqlConnectionClass1.connection.Open(); // Sonra temiz bir sayfa açalım
            string secilenOgrenciId = Request.QueryString["id"];


            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                // Eğer içeride kalmış, kapanmamış bir okuyucu varsa bağlantıyı tazeleyelim
            
            {
                
                SqlConnectionClass1.connection.Open();

            }

            // SQL'de tarihi gün bazında gruplayıp toplam yanlışı alıyoruz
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
                // X ekseni: Tarih, Y ekseni: O günkü toplam yanlış sayısı
                DateTime tarih = Convert.ToDateTime(dr["Gun"]);
                ChartGelisim.Series["Series1"].Points.AddXY(tarih.ToShortDateString(), dr["GunlukToplam"]);
            }

            dr.Close();
            SqlConnectionClass1.connection.Close();
        }

    }
}