<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="web sayfası.aspx.cs" Inherits="web_proje_1.web_sayfası" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <div class="container" style="margin-top: 50px; max-width: 800px;">
        
        
        <div style="border-bottom: 2px solid #333; padding-bottom: 10px; margin-bottom: 30px;">
            <h2 style="font-weight: bold; color: #333;">LogiMat Koçluk Paneli</h2>
            <p style="color: #666; font-style: italic;">Sınav Hazırlık Süreci Takip ve Analiz Sistemi</p>
        </div>

        
        <div style="line-height: 1.8; font-size: 16px; color: #444;">
            <p>Bu sistem, öğrencilerin matematik netlerini sadece takip etmekle kalmaz, yanlışlarının kökenine inerek <b>doğru teşhisler</b> koymanı sağlar.</p>
            
            <h4 style="margin-top: 30px; font-weight: bold;">Neler Yapabilirsin?</h4>
            <ul style="list-style-type: square; padding-left: 20px;">
                <li>Öğrenci listeni yönetebilir ve yeni kayıtlar ekleyebilirsin.</li>
                <li>Deneme sonuçlarına göre <b>Konu Dağılımı</b> ve <b>Hata Türü</b> analizi yapabilirsin.</li>
                <li>Öğrencilerin gelişimini grafiklerle görselleştirebilirsin.</li>
            </ul>
        </div>

        
        <div style="margin-top: 40px; background-color: #f9f9f9; padding: 20px; border-left: 5px solid #2c3e50;">
            <h4 style="margin-top: 0;"><b>İşlemlere Başla</b></h4>
            <p>Öğrenci listesine gitmek ve analiz yapmak için aşağıdaki butonu kullanabilirsin:</p>
            <a href="Panel.aspx" class="btn btn-default" style="border: 1px solid #333; font-weight: bold;">
                Öğrenci Listesini Aç →
            </a>
        </div>

        
        <p style="margin-top: 50px; font-size: 13px; color: #999; text-align: center;">
            Geliştiren Cihan Tuna Sarı
        </p>

    </div>

</asp:Content>
