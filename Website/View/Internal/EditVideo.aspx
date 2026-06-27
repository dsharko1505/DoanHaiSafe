<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="EditVideo.aspx.cs" Inherits="View_Internal_EditVideo" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%-- 
1. Chỉnh sửa thêm, cập nhật
2. Chỉnh sửa giao diện,
3. Chỉnh sửa xem
--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="page-title">
    <h3><asp:Literal ID="ltrTitle" runat="server"></asp:Literal></h3>
</div>
<div class="clearfix"></div>

    <div class="x_panel">
        <div class="x_title">
            <h2>Thông tin chung</h2>
            <div class="clearfix"></div>
        </div>
        <div class="x_content">
            <div class="form-horizontal form-label-left input_mask">
                <p> <asp:Label ID="lbMessage" runat="server"></asp:Label> </p>
                <div class="form-group">
                    <asp:Label ID="Label2" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtName" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Text="(*)" ControlToValidate="txtName">(*)</asp:RequiredFieldValidator> 
                        Chủ đề *</asp:Label>
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtName" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>
                    </div>
                </div>
                <div class="form-group">
                    <asp:Label ID="Label3" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtName" runat="server">                        
                        Mô tả và nội dung *</asp:Label>
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <CKEditor:CKEditorControl ID="txtContent" runat="server" Height="150" CssClass="txteditor">
                        </CKEditor:CKEditorControl>   
                    </div>
                </div>
                <div class="form-group mtop10">
                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtYoutubeUrl" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Text="(*)" ControlToValidate="txtYoutubeUrl">(*)</asp:RequiredFieldValidator> Link YouTube *</asp:Label>
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtYoutubeUrl" CssClass="form-control col-md-7 col-xs-12" runat="server" placeholder="https://www.youtube.com/watch?v=..."></asp:Textbox>
                        <small class="text-muted">Ví dụ: https://www.youtube.com/watch?v=xxxxx hoặc https://youtu.be/xxxxx</small>
                    </div>
                </div>
                    
                <div class="form-group mtop20">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />
                    <asp:Button ID="btnCancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" Text="Xóa" runat="server" CausesValidation="false" />
                </div>  
            </div>
        </div>
       
    </div>

</asp:Content>
