<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Profile.aspx.cs" Inherits="View_Personal_Profile" %>
<%@ Register Src="~/View/UserControl/NavProfile.ascx" TagPrefix="uc1" TagName="NavProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3>Thông tin cá nhân</h3>
    </div>
</div>
<div class="row">
<div class="col-md-8 col-sm-8 col-xs-12">
    <div class="x_panel">        
        <div class="x_content">                
            <div class="form-horizontal form-label-left">
                <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
                <div class="form-group">    
                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtFullname" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtFullname">(*)</asp:RequiredFieldValidator> Họ tên *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtFullname" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">
                    <asp:Label ID="Label2" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtAddress" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtAddress">(*)</asp:RequiredFieldValidator> Địa chỉ *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtAddress" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">
                    <asp:Label ID="Label3" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtPhone" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtPhone">(*)</asp:RequiredFieldValidator> Điện thoại *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtPhone" CssClass="form-control col-md-7 col-xs-12 numeric" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">
                    <asp:Label ID="Label4" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtEmail" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtEmail">(*)</asp:RequiredFieldValidator> Email *</asp:Label>   
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtEmail" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">
                    <asp:Label ID="Label5" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtPosition" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtPosition">(*)</asp:RequiredFieldValidator> Chức vụ *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtPosition" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">
                    <asp:Label ID="Label7" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtBirthday" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtBirthday">(*)</asp:RequiredFieldValidator> Ngày sinh * </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtBirthday" placeholder="ngày/tháng/năm" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group skin-flat">
                    <asp:Label ID="Label6" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="rdbGender" runat="server">
                        Giới tính </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:RadioButtonList ID="rdbGender" runat="server">
                            <asp:ListItem Value="0">Không xác định</asp:ListItem>
                            <asp:ListItem Value="1">Nam</asp:ListItem>
                            <asp:ListItem Value="2">Nữ</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>                        
                <div class="form-group">
                    <asp:Label ID="Label8" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtDescription" runat="server">
                        Mô tả</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtDescription" CssClass="form-control col-md-7 col-xs-12" TextMode="MultiLine" Rows="3" runat="server"></asp:Textbox>                
                    </div>
                </div>            
                <div class="form-group">
                    <div class="col-md-8 col-sm-8 col-xs-12 col-md-offset-3">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                  
                        <asp:Button ID="btnEdit" CssClass="btn btn-primary" OnClick="btnEdit_Click" Text="Chỉnh sửa" runat="server" />                                      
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