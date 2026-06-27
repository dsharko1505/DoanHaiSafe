<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="NotFound.aspx.cs" Inherits="View_NotFound" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="page-title">
    <div class="">
        <h3>
            Nội dung không tồn tại hoặc bị xóa
        </h3>
    </div>
</div>
<div class="row">
<div class="col-md-12 col-sm-12 col-xs-12">    
    <p> <asp:Label ID="lbMessage" CssClass="text-warning" Text="Không tìm thấy nội dung bạn yêu cầu (Có thể nội dung đã bị xóa)." runat="server"></asp:Label>  </p>     
    <div class="mtop40">           
        <asp:HyperLink ID="hplBack" CssClass="btn btn-primary" runat="server"><i class="fa fa-arrow-left" aria-hidden="true"></i> Trở về</asp:HyperLink>                                          
    </div>          
</div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
</asp:Content>

