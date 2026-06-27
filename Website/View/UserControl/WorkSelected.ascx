<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WorkSelected.ascx.cs" Inherits="View_UserControl_WorkSelected" %>
<script type="text/javascript">
    function BindEvents2() {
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
            <asp:Label ID="Label7" CssClass="control-label" AssociatedControlID="lbWorkSelected" runat="server">
                    Danh sách được chọn * </asp:Label>                                    
                <asp:ListBox ID="lbWorkSelected" ValidationGroup="other" CssClass="form-control" Rows="8" SelectionMode="multiple" runat="server">                                    
                </asp:ListBox>                              
        </div>
        <div class="form-group">                       
            <asp:LinkButton ID="lbtRemoveAll" title="Xóa tất cả" Visible="false" CssClass="btn btn-default btn-remove" ValidationGroup="other" OnClick="lbtRemoveAll_Click" runat="server"><i class="fa fa-angle-double-right" aria-hidden="true"></i></asp:LinkButton>
            <asp:LinkButton ID="lbtRemove" title="Xóa đã chọn" CssClass="btn btn-default" ValidationGroup="other" OnClick="lbtRemove_Click" runat="server"><i class="fa fa-angle-right" aria-hidden="true"></i></asp:LinkButton>
            <asp:Label ID="lbRemove" runat="server"></asp:Label>
        </div>
        <div class="form-group">    
            <asp:Label ID="Label6" CssClass="control-label" AssociatedControlID="ddlMainMember" runat="server">
                Chịu trách nhiệm chính * </asp:Label>                         
                <asp:DropDownList ID="ddlMainMember" AppendDataBoundItems="true" ValidationGroup="other" CssClass="form-control" runat="server">
                    <asp:ListItem Value="0">-- Chọn thành viên --</asp:ListItem>
                </asp:DropDownList>                         
        </div>
    </div>                
    <div class="col-md-6 col-sm-6 col-xs-12 over">      
        <div class="form-group">    
            <asp:Label ID="Label8" CssClass="control-label" AssociatedControlID="lbUserList" runat="server">
                Danh sách tài khoản </asp:Label>                                    
            <asp:ListBox ID="lbUserList" CssClass="form-control select" Rows="8" ValidationGroup="other" SelectionMode="multiple" runat="server" >                                    
            </asp:ListBox>                              
        </div>
        <div class="form-group">
            <asp:LinkButton ID="lbtAdd" title="Thêm đã chọn" CssClass="btn btn-default btn-add" ValidationGroup="other" OnClick="lbtAdd_Click" runat="server"><i class="fa fa-angle-left" aria-hidden="true"></i></asp:LinkButton>
            <asp:LinkButton ID="lbtAddAll" title="Thêm tất cả" CssClass="btn btn-default" ValidationGroup="other" OnClick="lbtAddAll_Click" runat="server"><i class="fa fa-angle-double-left" aria-hidden="true"></i></asp:LinkButton>                    
            <asp:Label ID="lbAdd" runat="server"></asp:Label>
        </div>                    
        <div class="form-group"> 
            <asp:Label ID="Label9" CssClass="control-label" AssociatedControlID="ddlGroupFillter" runat="server">
                Lọc theo phòng ban </asp:Label>
            <asp:DropDownList ID="ddlGroupFillter" AppendDataBoundItems="true" ValidationGroup="other" AutoPostBack="true" 
                OnSelectedIndexChanged="ddlGroupFillter_SelectedIndexChanged" CssClass="form-control" runat="server">
                <asp:ListItem Value="0">-- Tất cả phòng ban --</asp:ListItem>
            </asp:DropDownList>                                                            
        </div>
    </div>                
</div>
    <script type="text/javascript">
        Sys.Application.add_load(BindEvents2);
        </script> 
</ContentTemplate>
</asp:UpdatePanel>