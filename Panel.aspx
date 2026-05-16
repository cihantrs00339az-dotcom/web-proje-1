<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="Panel.aspx.cs" Inherits="web_proje_1.Panel" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
        <div class="container" style="margin-top: 30px;">
        <div class="row">
            <div class="col-md-12">
                <div class="panel panel-default" style="border-radius: 10px; box-shadow: 0 4px 8px rgba(0,0,0,0.1);">
                    
                    <div class="panel-heading" style="background-color: #2c3e50; color: white; border-radius: 10px 10px 0 0; padding: 15px;">
                        <h3 class="panel-title" style="font-weight: bold; font-size: 18px;">
                            </i> Öğrenci Takip Listesi
                        </h3>
                    </div>

                    <div class="panel-body">
                        
                        <div class="table-responsive">
                            <asp:GridView ID="GridView1" runat="server" CssClass="table table-hover table-striped" GridLines="None" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="AdSoyad" HeaderText="Öğrenci Adı" />
                                    <asp:BoundField DataField="Email" HeaderText="E-posta" />
                                    <asp:TemplateField HeaderText="İşlemler">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnIncele" runat="server" CommandName="Incele" CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-info btn-sm" style="border-radius: 4px;">
                                                <i class="glyphicon glyphicon-search"></i> İncele
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="BekleyenSayisi" HeaderText="Bekleyen Görev" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                
                <div style="margin-top: 20px;">
                    <asp:Button ID="btnCikis" runat="server" Text="Çıkış" CssClass="btn btn-danger" OnClick="btnCikis_Click" />
                </div>
            </div>
        </div>
    </div>
    
</asp:Content>
