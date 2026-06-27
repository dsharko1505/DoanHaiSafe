<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="View_Personal_ChangePassword" %>
<%@ Register Src="~/View/UserControl/NavProfile.ascx" TagPrefix="uc1" TagName="NavProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3>Thay đổi mật khẩu</h3>
    </div>
</div>
<div class="row">
<div class="col-md-8 col-sm-8 col-xs-12">
    <div class="x_panel">        
        <div class="x_content">                
            <div class="form-horizontal form-label-left">
                <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
                <div class="form-group">    
                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtOldPassword" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtOldPassword">(*)</asp:RequiredFieldValidator> Mật khẩu hiện tại *</asp:Label>            
                    <div class="col-md-6 col-sm-6 col-xs-12">
                        <asp:Textbox ID="txtOldPassword" TextMode="Password" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">    
                    <asp:Label ID="Label2" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtNewPassword" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtNewPassword">(*)</asp:RequiredFieldValidator> Mật khẩu mới *</asp:Label>            
                    <div class="col-md-6 col-sm-6 col-xs-12">
                        <asp:Textbox ID="txtNewPassword" TextMode="Password" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">    
                    <asp:Label ID="Label3" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtRepeatPassword" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtRepeatPassword">(*)</asp:RequiredFieldValidator> Xác nhận mật khẩu *</asp:Label>            
                    <div class="col-md-6 col-sm-6 col-xs-12">
                        <asp:Textbox ID="txtRepeatPassword" TextMode="Password" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-md-6 col-sm-6 col-xs-12 col-md-offset-3">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                  
                        <asp:Button ID="btnEdit" CssClass="btn btn-primary" OnClick="btnEdit_Click" Text="Hủy" runat="server" />                                      
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
<div class="col-md-3 col-xs-12">
    <uc1:NavProfile runat="server" id="NavProfile" />
</div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>