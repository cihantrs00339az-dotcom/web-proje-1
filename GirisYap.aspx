<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="GirisYap.aspx.cs" Inherits="web_proje_1.GirisYap" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <div class="container" style="margin-top: 80px;">
        <div class="row">
            <!-- ekranın ortasına alıyormuş -->
            <div class="col-md-4 col-md-offset-4 col-sm-6 col-sm-offset-3">
                
                
                <div class="panel panel-primary" style="border-radius: 10px; box-shadow: 0px 4px 15px rgba(0,0,0,0.2);">
                    
                    
                    <div class="panel-heading" style="border-top-left-radius: 8px; border-top-right-radius: 8px;">
                        <h3 class="panel-title text-center" style="font-size: 20px; font-weight: bold;">
                            <i class="glyphicon glyphicon-lock"></i> Sisteme Giriş Yap
                        </h3>
                    </div>
                    
                    
                    <div class="panel-body" style="padding: 30px;">
                        
                        
                        <div class="form-group">
                            <label style="color: #555;">E-posta Adresi</label>
                            <asp:TextBox ID="txtEposta" runat="server" CssClass="form-control" placeholder="E-postanızı girin..." style="border-radius: 5px;"></asp:TextBox>
                        </div>
                        
                        
                        <div class="form-group" style="margin-top: 15px;">
                            <label style="color: #555;">Şifre</label>
                            <asp:TextBox ID="txtSifre" runat="server" CssClass="form-control" TextMode="Password" placeholder="Şifrenizi girin..." style="border-radius: 5px;"></asp:TextBox>
                        </div>
                        
                        
                        <div style="margin-top: 25px;">
                            <asp:Button ID="btnGiris" runat="server" Text="GİRİŞ YAP" CssClass="btn btn-primary btn-block" Font-Bold="true" OnClick="btnGiris_Click" style="border-radius: 5px; padding: 10px; font-size: 16px;" />
                        </div>
                        
                        
                        <div class="text-center" style="margin-top: 15px;">
                            <asp:Label ID="lblHata" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
                        </div>
                    </div>
                    
                    
                    <div class="panel-footer text-center" style="background-color: #f9f9f9; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;">
                        Hesabın yok mu? <a href="Kayit.aspx" style="font-weight: bold; color: #2c3e50;">Hemen Kayıt Ol</a>
                    </div>
                    
                </div>
                

            </div>
        </div>
    </div>

</asp:Content>
