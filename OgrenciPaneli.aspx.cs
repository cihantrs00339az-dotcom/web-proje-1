using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using web_proje_1.classes;

namespace web_proje_1
{
    public partial class OgrenciPaneli : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["kullaniciId"] == null)
            {
                Response.Redirect("GirisYap.aspx");
                return;
            }

            string ogrenciId = Session["kullaniciId"].ToString();

            
            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Open();
            }

            
            lblHosgeldin.Text = "Hoş geldin, " + Session["kullanici"].ToString() + "!";

            
            SqlCommand komutSay = new SqlCommand("SELECT COUNT(*) FROM Gorevler WHERE OgrenciId=@p1 AND Durum='Tamamlandı'", SqlConnectionClass1.connection);
            komutSay.Parameters.AddWithValue("@p1", ogrenciId);
            int tamamlanan = (int)komutSay.ExecuteScalar();
            lblSayac.Text = "Tebrikler! Toplamda " + tamamlanan + " görev tamamladın.";

            
            if (!IsPostBack)
            {
                SqlCommand komutTablo = new SqlCommand("SELECT GorevId, GorevMetni, Tarih, Durum FROM Gorevler WHERE OgrenciId=@p1", SqlConnectionClass1.connection);
                komutTablo.Parameters.AddWithValue("@p1", ogrenciId);

                SqlDataReader dr = komutTablo.ExecuteReader();
                GridView1.DataSource = dr;
                GridView1.DataBind();
                dr.Close();
            }

            SqlConnectionClass1.connection.Close();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            Session.Abandon();

            
            Response.Redirect("GirisYap.aspx");
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            
            if (e.CommandName == "Bitirdim")
            {
                
                int index = Convert.ToInt32(e.CommandArgument);
                string secilenGorevId = GridView1.DataKeys[index].Value.ToString();

                if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                {
                    SqlConnectionClass1.connection.Open();
                }

                
                SqlCommand komutUpdate = new SqlCommand("UPDATE Gorevler SET Durum='Onay Bekliyor' WHERE GorevId=@p1", SqlConnectionClass1.connection);
                komutUpdate.Parameters.AddWithValue("@p1", secilenGorevId);
                komutUpdate.ExecuteNonQuery();

                SqlConnectionClass1.connection.Close();

                
                Response.Redirect(Request.RawUrl);
            }
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ogrenciId = Session["kullaniciId"].ToString();
            string secilenDurum = DropDownList1.SelectedValue; 

            if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
            {
                SqlConnectionClass1.connection.Open();
            }

            
            SqlCommand filtrele = new SqlCommand("SELECT GorevId, GorevMetni, Tarih, Durum FROM Gorevler WHERE OgrenciId=@p1 AND Durum LIKE @p2", SqlConnectionClass1.connection);
            filtrele.Parameters.AddWithValue("@p1", ogrenciId);
            filtrele.Parameters.AddWithValue("@p2", secilenDurum);

            SqlDataReader dr = filtrele.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();

            dr.Close();
            SqlConnectionClass1.connection.Close();
        }
    }
}