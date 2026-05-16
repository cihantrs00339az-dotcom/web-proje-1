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
    public partial class Gorevler : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] != null && Session["Rol"].ToString() == "Öğrenci")
            {
                Response.Redirect("OgrenciPaneli.aspx");
                return; 
            }

            
            string gelenId = Request.QueryString["id"];

            if (string.IsNullOrEmpty(gelenId))
            {
                Response.Redirect("Panel.aspx");
                return;
            }

            if (!IsPostBack)
            {
                if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                {
                    SqlConnectionClass1.connection.Open();
                }

               
                SqlCommand komutGorev = new SqlCommand("SELECT GorevId, GorevMetni, Tarih, Durum FROM Gorevler WHERE OgrenciId=@p1 ORDER BY Tarih DESC", SqlConnectionClass1.connection);
                komutGorev.Parameters.AddWithValue("@p1", gelenId);

                SqlDataReader drGorev = komutGorev.ExecuteReader();
                GridView1.DataSource = drGorev; 
                GridView1.DataBind();
                drGorev.Close();

                SqlConnectionClass1.connection.Close();
            }

        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Tamamla")
            {
                
                int index = Convert.ToInt32(e.CommandArgument);
                string secilenGorevId = GridView1.DataKeys[index].Value.ToString();

                if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                {
                    SqlConnectionClass1.connection.Open();
                }

                
                SqlCommand komutUpdate = new SqlCommand("UPDATE Gorevler SET Durum='Tamamlandı' WHERE GorevId=@p1", SqlConnectionClass1.connection);
                komutUpdate.Parameters.AddWithValue("@p1", secilenGorevId);
                komutUpdate.ExecuteNonQuery();

                SqlConnectionClass1.connection.Close();

                
                Response.Redirect(Request.RawUrl);
            }
        }

    }
}