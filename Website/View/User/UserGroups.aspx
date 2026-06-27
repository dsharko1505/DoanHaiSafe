<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="UserGroups.aspx.cs" Inherits="View_User_UserGroups" %>
<%@ Register Src="NavUser.ascx" TagPrefix="uc1" TagName="NavUser" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <p> <asp:Label ID="lbResult" CssClass="text-success" runat="server"></asp:Label> </p>
<div class="page-title">
    <div class="">
        <h3>Danh sách phòng ban</h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<p> <asp:Label ID="lbMessage" runat="server"></asp:Label></p>        
<div class="clearfix"></div>
<div class="row mtop10">
<div class="col-md-8 col-xs-12">
    <div class="x_panel">
        
        <asp:Panel ID="pnToolbox" CssClass="row x_title" DefaultButton="btnSearch" runat="server">
            <div class="col-md-3 col-xs-12 mright10">
                <asp:TextBox ID="txtSearch" placeholder="Nhập từ khóa..." CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-3 col-xs-12">
                <asp:Button ID="btnSearch" OnClick="btnSearch_Click" CssClass="btn btn-primary" Text="Tìm" runat="server" />
            </div>
            <div class="pull-right">
                <asp:Button ID="btnDelete" CssClass="btn btn-danger btn-delete" OnClick="btnDelete_Click" Text="Xóa đã chọn" runat="server" />        
            </div>
        </asp:Panel>
        <div class="x_content">     
            
            <table id="datatable-checkbox" class="table table-bordered bulk_action">
                <thead>
                <tr>
                    <th class="skin-flat">
                        <input type="checkbox" id="check-all" name="check-all" />
                    </th>
                    <th>Tên đơn vị</th>
                    <th>Danh sách phòng/ban</th>
                    <th>Thứ tự</th>
                    <th>Hành động</th>
                </tr>
                </thead>
                <tbody>
                <asp:Repeater ID="repUserGroup" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td class="skin-flat">                            
                                <input type="checkbox" value="<%#  Eval("ID") %>" name="table_records">
                                <asp:HiddenField ID="hdfID" Value='<%#  Eval("ID") %>' runat="server" />
                            </td>
                            <td><%# Eval("Name") %> 
                            
                            </td>
                            <td><table style="width:100%;font-size:14px;">
                                <asp:Repeater ID="repGroup" OnItemCommand="repGroup_ItemCommand" runat="server">
                                    <ItemTemplate>
                                        <tr> <td> &nbsp;&nbsp; <%# Eval("Name") %> </td>
                                            <td class="text-right"> <a href="<%# SystemControl.Connect.Link.EditUserGroup(Convert.ToInt32(Eval("ID"))) %>"> 
                                            <i class="fa fa-edit"></i> Sửa </a> &nbsp;
                                            <asp:LinkButton ID="lbtDelete" CssClass="text-danger btn-delete-inner" CommandName="delete" CommandArgument='<%# Eval("ID") %>' runat="server"> 
                                                <i class="fa fa-remove"></i> Xóa </a>
                                            </asp:LinkButton>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <tr> <td colspan="2">
                                    &nbsp;&nbsp; <a href="<%# SystemControl.Connect.Link.AddUserGroup(Convert.ToInt32(Eval("ID"))) %>"> 
                                    <i class="fa fa-plus"></i> Thêm phòng/ban </a> </td>
                                </tr>
                            </table></td>
                            <td><%# Eval("Order") %></td>
                            <td>
                                <a href="<%# SystemControl.Connect.Link.EditUserGroup(Convert.ToInt32(Eval("ID").ToString())) %>" class="btn btn-default btn-sm" title="Chỉnh sửa"><i class="fa fa-pencil" aria-hidden="true"></i></a>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                </tbody>
            </table>
            <uc1:Pager runat="server" ID="Pager" />
        </div>
    </div>
</div>
<div class="col-md-3 col-xs-12">
    <uc1:NavUser runat="server" id="NavUser" />
</div>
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