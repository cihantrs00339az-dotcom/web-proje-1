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
    public partial class Panel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["kullanici"] == null)
            {
                
                Response.Redirect("GirisYap.aspx");
                return;
            }
            
            {
                
                if (Session["Rol"] != null && Session["Rol"].ToString() == "Öğrenci")
                {
                    Response.Redirect("OgrenciPaneli.aspx"); 
                    return;
                }
                
                if (!IsPostBack)
                    {
                        if (SqlConnectionClass1.connection.State == System.Data.ConnectionState.Closed)
                        {
                            SqlConnectionClass1.connection.Open();
                        }

                        
                        string sorgu = @"SELECT Id, AdSoyad, Email, 
                (SELECT COUNT(*) FROM Gorevler WHERE Gorevler.OgrenciId = Kullanicilar.Id AND Durum = 'Onay Bekliyor') AS BekleyenSayisi 
                FROM Kullanicilar WHERE Rol = 'Öğrenci'";

                        SqlCommand komut = new SqlCommand(sorgu, SqlConnectionClass1.connection);
                        SqlDataReader dr = komut.ExecuteReader();

                        GridView1.DataSource = dr;
                        GridView1.DataBind();

                        dr.Close();
                        SqlConnectionClass1.connection.Close();
                    
                }
                }
            }
        
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            
            if (e.CommandName == "Incele")
            {
                string ogrenciId = e.CommandArgument.ToString();

                
                Response.Redirect("Analiz.aspx?id=" + ogrenciId);
            }
        }

        protected void btnCikis_Click(object sender, EventArgs e)
        {
            
            Session.Abandon();
            Session.Clear();
            
            Response.Redirect("GirisYap.aspx");
        }
    }
    }
