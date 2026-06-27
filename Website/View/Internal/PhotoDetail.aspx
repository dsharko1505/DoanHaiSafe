<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="PhotoDetail.aspx.cs" Inherits="View_Internal_PhotoDetail" %>
<%@ Register Src="~/View/Internal/NavDocument.ascx" TagPrefix="uc1" TagName="NavDocument" %>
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
        
        <asp:Repeater ID="repImages" runat="server">
        <ItemTemplate>
            <div class="col-md-3 col-xs-6 imgScale"> 
			    <a href="<%# Container.DataItem %>" data-fancybox-group="thumb" class="fancybox"><img src="<%# SystemControl.Connect.Thumbnail.ThumbnailImage(Container.DataItem.ToString()) %>" /></a>
            </div>
        </ItemTemplate>
        </asp:Repeater>        
        
    </div>
    <div class="col-md-3 col-xs-12">    
        <uc1:NavDocument runat="server" ID="NavDocument" />
    </div>
</div>      
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">   
    <script type='text/javascript'>          
        $(document).ready(function () {
            
        });
    </script>
</asp:Content>
