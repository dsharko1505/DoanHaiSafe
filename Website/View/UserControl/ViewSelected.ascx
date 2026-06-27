<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ViewSelected.ascx.cs" Inherits="View_UserControl_ViewSelected" %>
<script type="text/javascript">
    function BindEvents1() {
        $(document).ready(function () {
            $(".select option").dblclick(function () {
                eval($(this).closest(".over").find(".btn-add").attr('href'));
            });
            $(".btn-remove").click(function () {
                return confirm("Xóa tất cả danh sách. Bạn có chắc chắn ?");
            });
        });
    }
</script>
<asp:UpdatePanel ID="UpdatePanel2" runat="server">
<ContentTemplate>
<div class="form-horizontal form-label-left input_mask">                 
    <div class="col-md-6 col-sm-6 col-xs-12">      
        <div class="form-group">    
            <asp:Label ID="Label10" CssClass="control-label" AssociatedControlID="lbViewSelected" runat="server">
                    Danh sách được chọn </asp:Label>            
            <asp:ListBox ID="lbViewSelected" CssClass="form-control" Rows="8" ValidationGroup="other" SelectionMode="multiple" runat="server">                                    
            </asp:ListBox>   
        </div>              
        <div class="form-group">    
            <asp:LinkButton ID="lbtRemoveAll" title="Xóa tất cả" Visible="false" CssClass="btn btn-default btn-remove" ValidationGroup="other" OnClick="lbtRemoveAll_Click" runat="server"><i class="fa fa-angle-double-right" aria-hidden="true"></i></asp:LinkButton>
            <asp:LinkButton ID="lbtRemove" title="Xóa đã chọn" CssClass="btn btn-default" ValidationGroup="other" OnClick="lbtRemove_Click" runat="server"><i class="fa fa-angle-right" aria-hidden="true"></i></asp:LinkButton>                        
            <asp:Label ID="lbRemove" runat="server"></asp:Label>
        </div>                    
    </div>                
    <div class="col-md-6 col-sm-6 col-xs-12 over">      
        <div class="form-group">    
            <asp:Label ID="Label12" CssClass="control-label" AssociatedControlID="lbUserList" runat="server">
                Danh sách tài khoản </asp:Label>                                    
            <asp:ListBox ID="lbUserList" CssClass="form-control select" ValidationGroup="other" Rows="8" SelectionMode="multiple" runat="server" >                                    
            </asp:ListBox>    
        </div>
        <div class="form-group">   
            <asp:LinkButton ID="lbtAdd" title="Thêm tất cả" CssClass="btn btn-default btn-add" ValidationGroup="other" OnClick="lbtAdd_Click" runat="server"><i class="fa fa-angle-left" aria-hidden="true"></i></asp:LinkButton>
            <asp:LinkButton ID="lbtAddAll" title="Thêm đã chọn" CssClass="btn btn-default" ValidationGroup="other" OnClick="lbtAddAll_Click" runat="server"><i class="fa fa-angle-double-left" aria-hidden="true"></i></asp:LinkButton>                        
            <asp:Label ID="lbAdd" runat="server"></asp:Label>
        </div>                    
        <asp:Panel CssClass="form-group" ID="pnFill" runat="server"> 
            <asp:Label ID="Label13" CssClass="control-label" AssociatedControlID="ddlGroupFillter" runat="server">
                Lọc theo phòng ban </asp:Label> 
            <asp:DropDownList ID="ddlGroupFillter" AppendDataBoundItems="true" ValidationGroup="other" AutoPostBack="true" OnSelectedIndexChanged="ddlGroupFillter_SelectedIndexChanged" CssClass="form-control" runat="server">
                <asp:ListItem Value="0">-- Tất cả phòng ban --</asp:ListItem>
            </asp:DropDownList> 
        </asp:Panel>
    </div>                                          
</div>  
    <script type="text/javascript">
        Sys.Application.add_load(BindEvents1);
    </script>    
</ContentTemplate>
</asp:UpdatePanel>