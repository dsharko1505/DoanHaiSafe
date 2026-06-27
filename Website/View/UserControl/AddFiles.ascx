<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AddFiles.ascx.cs" Inherits="View_UserControl_AddFiles" %>
<script type="text/javascript">
    function BindEventsAddFile() {
        $(document).ready(function () {
            $("#<%=btnDuyet.ClientID %>").click(function () {                
                var finder = new CKFinder();
                finder.selectActionFunction = function (fileUrl) {
                    $('#<%=txtFile.ClientID %>').val(fileUrl);
                    $("#<%= btnAddFile.ClientID %>").trigger("click");
                    
                };
                finder.popup();
            });
        });
    }
</script>

<asp:UpdatePanel ID="UpdatePanel2" runat="server">
<ContentTemplate>
<asp:Panel ID="pnAddFile" CssClass="form-addfile" runat="server">
    <div class="form-group">    
        <asp:Label ID="Label11" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtFile" runat="server">
            Đính kèm </asp:Label>            
        <div class="col-md-8 col-sm-8 col-xs-12 addfile">
            <asp:Textbox ID="txtFile" Enabled="false" CssClass="form-control txtAddFile col-md-7 col-xs-12" style="background-color:#fff;" runat="server"></asp:Textbox>                                        
            <asp:HyperLink ID="btnDuyet" CssClass="fa fa-folder-open text-primary form-control-feedback right btnDuyet" runat="server"></asp:HyperLink>
        </div>                    
    </div>                    
    <div class="form-group"style="display:none;">                    
        <div class="col-md-3 col-sm-3 col-xs-12"></div>
        <div class="col-md-8 col-sm-8 col-xs-12">                        
            <asp:Button ID="btnAddFile" OnClick="btnAddFile_Click" ValidationGroup="addfile" CssClass="btn btn-primary btnAddFile" Text="Thêm vào danh sách" runat="server" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtFile" ValidationGroup="addfile"
            ErrorMessage="Bạn cần chọn file để thêm."></asp:RequiredFieldValidator>
        </div>
    </div>              
    <div class="form-group">
        <div class="col-md-3 col-sm-3 col-xs-12"></div>
        <div class="col-md-8 col-sm-8 col-xs-12">
            <table id="datatable-checkbox" class="table">
                <tbody>
                <asp:Repeater ID="repFiles" OnItemCommand="repFiles_ItemCommand" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td> 
                                <%# Eval("FileName") %> 
                                <asp:HiddenField ID="hdfPath" Value='<%# Eval("FullPath") %>' runat="server" />
                            </td>
                            <td>
                                <asp:Button ID="btnDelete" CommandName="DeleteThis" ValidationGroup="addfile1"
                                    CommandArgument='<%# Container.ItemIndex %>' Text="Xóa" runat="server" />
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div> 
</asp:Panel>
    <script type="text/javascript">
        Sys.Application.add_load(BindEventsAddFile);
    </script> 
</ContentTemplate>      
</asp:UpdatePanel>    