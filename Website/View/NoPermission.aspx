<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="NoPermission.aspx.cs" Inherits="View_NoPermission" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3>
            Chưa phân quyền
        </h3>
    </div>
</div>
<div class="row">
<div class="col-md-12 col-sm-12 col-xs-12">    
    <p> <asp:Label ID="lbMessage" CssClass="text-warning" Text="Xin lỗi, bạn không chưa được phân quyền để truy cập nội dung này." runat="server"></asp:Label>  </p>     
    <div class="mtop40">           
        <asp:HyperLink ID="hplBack" CssClass="btn btn-primary" runat="server"><i class="fa fa-arrow-left" aria-hidden="true"></i> Trở về</asp:HyperLink>                                          
    </div>          
</div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
