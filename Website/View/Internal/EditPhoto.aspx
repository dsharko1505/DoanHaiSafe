<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="EditPhoto.aspx.cs" Inherits="View_Internal_EditPhoto" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function BindEvents1() {
            $(document).ready(function () {
                $("#btnDuyet").click(function () {
                    var finder = new CKFinder();
                    finder.selectActionFunction = function (fileUrl) {
                        $('#<%=txtFile.ClientID %>').val(fileUrl);
                    };
                    finder.popup();
                });
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
<div class="page-title">    
    <h3><asp:Literal ID="ltrTitle" runat="server"></asp:Literal></h3>    
</div>
<div class="clearfix"></div>
<div class="row">
<div class="col-md-8 col-xs-12">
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
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Text="Bạn chưa nhập tên công việc !" ControlToValidate="txtName">(*)</asp:RequiredFieldValidator> Tiêu đề *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtName" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>                    
                </div>    
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="form-group">    
                    <asp:Label ID="Label11" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtFile" runat="server">
                       <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Text="Bạn chưa nhập tên công việc !" ValidationGroup="formother" ControlToValidate="txtFile">(*)</asp:RequiredFieldValidator> Chọn hình ảnh * </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtFile" ValidationGroup="formother" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                                        
                        <a id="btnDuyet" onclick='BrowseServer("images:/","<%= txtFile.ClientID%>");' class="fa fa-folder-open text-primary form-control-feedback right"></a>
                    </div>                    
                </div>                  
                <div class="form-group">    
                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" runat="server">
                    </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Button ID="btnAddFile" OnClick="btnAddFile_Click" CssClass="btn btn-primary" runat="server" Text="Thêm vào danh sách" />
                    </div>                    
                </div>                  
                <div class="clearfix"></div>   
                <div class="x_title mtop10">
                    <h2>Danh sách ảnh</h2>                                            
                </div>
                <div class="row">
                    <asp:Repeater ID="repListImg" OnItemCommand="repListImg_ItemCommand" runat="server">
                    <ItemTemplate>
                        <div class="col-md-3 col-sm-3 col-xs-6 image-add">
                            <asp:HiddenField ID="hdfUrl" Value='<%# Container.DataItem %>' runat="server" />
                            <img src="<%# Container.DataItem %>"/>
                            <asp:LinkButton ID="lbtDelete" CommandName="delete" CommandArgument='<%# Container.ItemIndex %>' ValidationGroup="formother1" CssClass="btn btn-sm btn-danger btn-remove" runat="server">
                                <i class="fa fa-times" aria-hidden="true"></i>
                            </asp:LinkButton>
                        </div>
                    </ItemTemplate>                
                    </asp:Repeater>
                </div>
                <script type="text/javascript">
                    Sys.Application.add_load(BindEvents1);
                </script>  
            </ContentTemplate>
            </asp:UpdatePanel>
                <div class="form-group mtop20">                    
                    <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                  
                    <asp:Button ID="btnCancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" Text="Xóa" runat="server" />                 
                </div>   
            </div>
            
        </div>
    </div>
</div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
</asp:Content>

