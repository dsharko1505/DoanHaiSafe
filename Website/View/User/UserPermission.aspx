<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="UserPermission.aspx.cs" Inherits="View_User_UserPermission" %>
<%--<%@ Register Src="NavUser.ascx" TagPrefix="uc1" TagName="NavUser" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3>Phân quyền tài khoản</h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
<div class="col-md-12 col-xs-12">
    <div class="x_panel">
        <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
        <div class="x_content">             
            <table id="datatable-checkbox" class="table table-bordered bulk_action">
                <thead>
                <tr>
                    <th>Menu</th>
                    <th>Tên quyền</th>
                    <th>Mô tả</th>
                    <th class="skin-flat">
                        <input type="checkbox" id="check-all" name="check-all" />
                    </th>
                </tr>
                </thead>
                <tbody>
                <asp:Repeater ID="repPermission" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td> 
                                <span class=""><%# (new SystemControl.Class.Permission()).LayTenModule(Eval("IDModule").ToString()) %></span>
                            </td>
                            <td> <span class="text-primary"> <%# Eval("Ten") %> </span>                                 
                            </td>
                            <td><%# Eval("MoTa") %></td>
                            <td class="skin-flat">
                                <asp:HiddenField ID="hdfID" Value='<%# Eval("ID") %>' runat="server" />
                                <asp:Literal ID="ltrCheckbox" runat="server"></asp:Literal>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                </tbody>
            </table>
            <div class="form-group">                
                <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                  
                <asp:Button ID="btnCancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" Text="Hủy" runat="server" />                                                      
            </div>    
        </div>
    </div>
 </div>
<%--<div class="col-md-3 col-xs-12">
    <uc1:NavUser runat="server" id="NavUser" />
</div>--%>
</div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {            
            $(".btn-delete").click(function () {                
                if ($("input[name=table_records]:checked").length > 0)
                    return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn !");
                else alert("Bạn cần chọn ít nhất 1 dòng để xóa !");
            });

        });
    </script>
</asp:Content>