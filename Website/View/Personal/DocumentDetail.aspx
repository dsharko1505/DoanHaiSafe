<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="DocumentDetail.aspx.cs" Inherits="View_Personal_DocumentDetail" %>
<%@ Register Src="~/View/UserControl/AttractmentList.ascx" TagPrefix="uc1" TagName="AttractmentList" %>
<%@ Register Src="~/View/UserControl/UserInObject.ascx" TagPrefix="uc1" TagName="UserInObject" %>
<%@ Register Src="~/View/Personal/NavPersonal.ascx" TagPrefix="uc1" TagName="NavPersonal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">    
    <h3><asp:Literal ID="ltrAlbumName" runat="server"></asp:Literal></h3>
    <p class="text-muted"><asp:Label ID="lbInfo" runat="server"></asp:Label>     
    </p>                
</div>
    <div class="clearfix"></div>
<div class="row mtop10">
    <div class="col-md-8 col-xs-12">        
        <div class="x_panel">                   
            <h2 class="x_title">Thông tin chi tiết</h2>
            <div class="x_content">
                <div class="text">
                <asp:Literal ID="ltrDetail" runat="server"></asp:Literal>
                </div>
                <table class="table table-hover mtop10">         
                    <uc1:AttractmentList runat="server" id="AttractmentList" /> 
                </table>
            </div>
            <div class="x_title mtop20">
                <h2>Thành viên được xem</h2>        
                <div class="clearfix"></div>
            </div>     
            <div class="x_content">    
                <uc1:UserInObject runat="server" id="UserExecute" />  
            </div>
        </div>
    </div>
    <div class="col-md-3 col-xs-12">    
        <uc1:NavPersonal runat="server" id="NavPersonal" />
    </div>
</div>      
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
