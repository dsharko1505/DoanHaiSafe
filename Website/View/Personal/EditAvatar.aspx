<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="EditAvatar.aspx.cs" Inherits="View_Personal_EditAvatar" %>
<%@ Register Src="~/View/UserControl/NavProfile.ascx" TagPrefix="uc1" TagName="NavProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">    
        $(document).ready(function () {
            $("#btnDuyet").click(function () {
                var btnDuyet = $(this);
                var finder = new CKFinder();
                finder.selectActionFunction = function (fileUrl) {
                    $('#<%=txtAvatar.ClientID %>').val(fileUrl);                    
                };
                finder.popup();
            });
        });    
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <p> <asp:Label ID="lbResult" CssClass="text-success" runat="server"></asp:Label> </p>
<div class="page-title">
    <div class="">
        <h3>
            Cập nhật ảnh đại diện
        </h3>
    </div>
</div>
<div class="row">
<div class="col-md-8 col-sm-8 col-xs-12">    
    <div class="x_panel">           
        <div class="x_content">                            
            <div class="form-horizontal form-label-left">                                
                <p> <asp:Label ID="lbMessage" CssClass="text-primary" Text="Avatar nên là hình vuông để được kết quả hiển thị tốt nhất ! " runat="server"></asp:Label>  </p>
                <div class="form-group">                                           
                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtAvatar" runat="server">
                        Chọn hình ảnh</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtAvatar" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                        <a id="btnDuyet" class="fa fa-folder-open text-primary form-control-feedback right"></a>
                    </div>                    
                </div> 
                <div class="form-group">
                    <div class="col-md-6 col-sm-6 col-xs-12 col-md-offset-3">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                                          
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
