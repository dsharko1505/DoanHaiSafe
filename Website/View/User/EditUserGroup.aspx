<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="EditUserGroup.aspx.cs" Inherits="View_User_EditUserGroup" %>
<%@ Register Src="NavUser.ascx" TagPrefix="uc1" TagName="NavUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrTitle" runat="server">Thêm phòng ban mới</asp:Literal></h3>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
<div class="col-md-8 col-xs-12">
    <div class="x_panel">
        <div class="x_title">
            <h2> <asp:Literal ID="ltrTitleSub" runat="server">Thông tin phòng ban</asp:Literal> </h2>        
            <div class="clearfix"></div>
        </div>
        <div class="x_content">            
            <div class="form-horizontal form-label-left input_mask">
                <p> <asp:Label ID="lbMessage" runat="server"></asp:Label> </p>
                <div class="form-group">
                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtGroupname" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtGroupname">(*)</asp:RequiredFieldValidator> Tên *</asp:Label>            
                    <div class="col-md-6 col-sm-6 col-xs-12">
                        <asp:Textbox ID="txtGroupname" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">
                    <asp:Label ID="Label2" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtDescription" runat="server">
                         Mô tả </asp:Label>            
                    <div class="col-md-6 col-sm-6 col-xs-12">
                        <asp:Textbox ID="txtDescription" TextMode="MultiLine" Rows="2" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">
                    <asp:Label ID="Label3" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtOrder" runat="server">
                         Thứ tự </asp:Label>            
                    <div class="col-md-6 col-sm-6 col-xs-12">
                        <asp:Textbox ID="txtOrder" TextMode="MultiLine" Rows="2" CssClass="form-control col-md-7 col-xs-12" Text="10" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-md-6 col-sm-6 col-xs-12 col-md-offset-3">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                  
                        <asp:Button ID="btnCancel" CssClass="btn btn-primary" ValidationGroup="other" OnClick="btnCancel_Click" Text="Xóa" runat="server" />                                      
                    </div>
                </div>    
            </div>
        </div>
    </div>
</div>
<div class="col-md-3 col-xs-12">
    <uc1:NavUser runat="server" id="NavUser" />
</div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

</asp:Content>
