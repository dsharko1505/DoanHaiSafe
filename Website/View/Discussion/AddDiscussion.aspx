<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="AddDiscussion.aspx.cs" Inherits="View_Discussion_AddDiscussion" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Src="~/View/UserControl/ViewSelected.ascx" TagPrefix="uc1" TagName="ViewSelected" %>
<%@ Register Src="~/View/UserControl/AddFiles.ascx" TagPrefix="uc1" TagName="AddFiles" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
<div class="page-title">
    <div class="">
        <h3>Tạo thảo luận mới</h3>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
<div class="col-md-8 col-xs-12">
    <div class="x_panel">
        <div class="x_title">
            <h2>Thông tin chung</h2>        
            <div class="clearfix"></div>
        </div>
        <div class="x_content">   
            <div class="form-horizontal form-label-left input_mask">
                <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
                <div class="form-group">    
                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtName" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtName">(*)</asp:RequiredFieldValidator> Tên chủ đề *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtName" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                
                <uc1:AddFiles runat="server" ID="AddFiles" />     
            </div>
        </div>
        <div class="x_title">
            <h2>Nội dung thảo luận</h2>    
            <div class="clearfix"></div>
        </div>
        <div class="x_content">            
            <CKEditor:CKEditorControl ID="txtContent" runat="server" Height="150" CssClass="txteditor">
            </CKEditor:CKEditorControl>
       </div>
        <div class="x_title mtop20">
            <h2>Tham gia thảo luận</h2>    
            <div class="clearfix"></div>
        </div>
        <div class="x_content">            
            <uc1:ViewSelected runat="server" id="ViewSelected" />      
            <div class="form-group">                    
                <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                  
                <asp:Button ID="btnCancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" Text="Xóa" runat="server" />                                                          
            </div>      
        </div>
        <script type="text/javascript">
            Sys.Application.add_load(BindEvents);
        </script>        
    </div>
</div>
</div>    
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        
        $(document).ready(function () {
            $(".btn-required").click(function () {
                return confirm("Hành động này sẽ gửi tin nhắn đến các thành viên liên quan. Bạn có chắc chắn ?");
            });

        });
    </script>
</asp:Content>