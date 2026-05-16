<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="Kayit.aspx.cs" Inherits="web_proje_1.Kayit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <div class="container" style="margin-top: 50px; max-width: 500px;">
        
        <!-- Başlık -->
        <div style="border-bottom: 2px solid #337ab7; padding-bottom: 10px; margin-bottom: 30px;">
            <h3 style="font-weight: bold; color: #333;">Sisteme Kayıt Ol</h3>
            <p style="color: #666; font-size: 14px;">LogiMat Koçluk paneline giriş yapmak için hesap oluşturun.</p>
        </div>

        
        <div style="background-color: #f9f9f9; padding: 25px; border: 1px solid #ddd;">
            
            <div class="form-group">
                <label>Ad Soyad:</label>
                <asp:TextBox ID="txtAdSoyad" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>E-posta Adresi:</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Belirleyeceğiniz Şifre:</label>
                <asp:TextBox ID="txtSifre" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>

            
            <div class="form-group" style="background-color: #e9f5ff; padding: 10px; border-left: 4px solid #337ab7; margin-top: 20px;">
                <label style="color: #337ab7;">Hesap Türünüz:</label>
                <p style="font-size: 12px; color: #555; margin-bottom: 5px;">Sistemi hangi amaçla kullanacağınızı seçin.</p>
                <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-control">
                    <asp:ListItem Text="Öğrenci Olarak Kaydol" Value="Öğrenci"></asp:ListItem>
                    <asp:ListItem Text="Koç / Öğretmen Olarak Kaydol" Value="Koç"></asp:ListItem>
                </asp:DropDownList>
            </div>
            
            <div style="margin-top: 25px;">
                
                <asp:Button ID="btnKayitOl" runat="server" Text="Kayıt İşlemini Tamamla" CssClass="btn btn-primary" style="width: 100%; font-weight: bold;" OnClick="btnKayitOl_Click" />
            </div>
            
            <div class="text-center" style="margin-top: 15px;">
                <asp:Label ID="lblMesaj" runat="server" Font-Bold="true"></asp:Label>
            </div>
        </div>
        
        
        <div style="margin-top: 20px; text-align: center; font-size: 14px;">
            Daha önce kayıt oldunuz mu? <a href="GirisYap.aspx" style="color: #337ab7; font-weight: bold;">Buradan Giriş Yapın</a>
        </div>

    </div>

</asp:Content>
