<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="Analiz.aspx.cs" Inherits="web_proje_1.Analiz" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="margin: 20px;">
        <h2>Teşhis ve Analiz Ekranı</h2>
        <hr />
        
        <!--  Analiz giriş formu -->
        <div style="border: 2px solid #2c3e50; padding: 20px; border-radius: 8px; width: 400px; margin-bottom: 30px;">
            <h4 style="color: #2c3e50;"> Yeni Teşhis Gir</h4>
            
            <b>Konu:</b><br />
            <asp:DropDownList ID="ddlKonu" runat="server" Width="100%" CssClass="form-control">
                <asp:ListItem>Temel Kavramlar</asp:ListItem>
                <asp:ListItem>Rasyonel Sayılar</asp:ListItem>
                <asp:ListItem>Üslü/Köklü İfadeler</asp:ListItem>
                <asp:ListItem>Oran/Orantı</asp:ListItem>
                <asp:ListItem>I. Dereceden Denklemler</asp:ListItem>
                <asp:ListItem>Denklem Kurma</asp:ListItem>
                <asp:ListItem>Problemler</asp:ListItem>
                <asp:ListItem>Geometri</asp:ListItem>
                <asp:ListItem>Sayısal Mantık</asp:ListItem>
            </asp:DropDownList>
            <br />

            <b>Hata Türü:</b><br />
            <asp:DropDownList ID="ddlHataTuru" runat="server" Width="100%" CssClass="form-control">
                <asp:ListItem>Bilgi Eksikliği</asp:ListItem>
                <asp:ListItem>İşlem Hatası</asp:ListItem>
                <asp:ListItem>Süre Yetişmedi</asp:ListItem>
                <asp:ListItem>Yanlış Okuma / Dikkat Dağınıklığı</asp:ListItem>
                <asp:ListItem>Stres / Panik</asp:ListItem>
            </asp:DropDownList>
            <br />

            <b>Yanlış/Boş Sayısı:</b><br />
            <asp:TextBox ID="txtYanlisSayisi" runat="server" TextMode="Number" Width="100%" CssClass="form-control"></asp:TextBox>
            <br />

            <asp:Button ID="btnAnalizKaydet" runat="server" Text="Teşhisi Kaydet" OnClick="btnAnalizKaydet_Click" CssClass="btn btn-success" Width="100%" />
            <br /><br />
            <asp:Label ID="lblAnalizMesaj" runat="server" Font-Bold="true"></asp:Label>
        </div>

    
       <!-- Grafikler yan yana geliyor -->
        <div style="display:flex; gap: 40px; flex-wrap: wrap;">
            <!-- Pasta grafik -->
            <asp:Chart ID="ChartHataAnalizi" runat="server" Width="450px">
                <Titles>
                    <asp:Title Text="Hata Türü Dağılımı" Font="Arial, 14pt, style=Bold"></asp:Title>
                </Titles>
                <Series>
                    <asp:Series Name="Series1" ChartType="Pie" IsValueShownAsLabel="True"></asp:Series>
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="ChartArea1">
                        <Area3DStyle Enable3D="True" />
                    </asp:ChartArea>
                </ChartAreas>
            </asp:Chart>

            <div class="col-md-4">
    <h4 class="text-center"><b>Konu Dağılımı (Yanlış Sayısı)</b></h4>
    <asp:Chart ID="ChartKonu" runat="server" Width="350px" Height="300px">
        <Series>
            <asp:Series Name="Series1" ChartType="Pie" IsValueShownAsLabel="True" CustomProperties="PieLabelStyle=Inside"></asp:Series>
        </Series>
        <ChartAreas>
            <asp:ChartArea Name="ChartArea1"></asp:ChartArea>
        </ChartAreas>
        <Legends>
            <asp:Legend Name="Legend1" Alignment="Center" Docking="Bottom"></asp:Legend>
        </Legends>
    </asp:Chart>
</div>

            <!-- Çizgi Grafik -->
            <asp:Chart ID="ChartGelisim" runat="server" Width="550px">
                <Titles>
                    <asp:Title Text="Hataların Zamanla Değişimi" Font="Arial, 14pt, style=Bold"></asp:Title>
                </Titles>
                <Series>
                    <asp:Series Name="Series1" ChartType="Line" BorderWidth="3" MarkerStyle="Circle" IsValueShownAsLabel="True"></asp:Series>
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="ChartArea1">
                        <AxisX Title="Tarih"></AxisX>
                        <AxisY Title="Yanlış Sayısı"></AxisY>
                    </asp:ChartArea>
                </ChartAreas>
            </asp:Chart>
        </div>
    </div>
</asp:Content>
