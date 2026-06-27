<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="ChangeUserSelected.aspx.cs" Inherits="View_Text_ChangeUserSelected" %>
<%@ Register Src="~/View/UserControl/ViewSelected.ascx" TagPrefix="uc1" TagName="ViewSelected" %>
<%@ Register Src="~/View/Text/ViewTextSelected.ascx" TagPrefix="uc1" TagName="ViewTextSelected" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrObjectName" runat="server"></asp:Literal></h3>        
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
    <div class="col-md-8 col-xs-12">
        <div class="x_panel">    
            <div class="x_title">
                <h2><asp:Literal ID="ltrEditName" runat="server"></asp:Literal></h2>        
                <div class="clearfix"></div>
            </div>      
            <div class="x_content">    
                <p>
                    <asp:Label ID="lbMessage" runat="server"></asp:Label>        
                </p>
                <uc1:ViewTextSelected runat="server" ID="ViewTextSelected" />
                <div class="form-group mtop10">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-danger btn-required-work" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                  
                    <asp:Button ID="btnCancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" Text="Hủy" runat="server" />                                               
                </div>   
            </div> 
        </div>
    </div>
    
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $(".btn-required-work").click(function () {
                return confirm("Hành động này sẽ gửi tin nhắn đến các thành viên liên quan. Bạn có chắc chắn ?");
            });

        });
    </script>
</asp:Content>