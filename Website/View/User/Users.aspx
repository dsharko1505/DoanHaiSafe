<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Users.aspx.cs" Inherits="View_User_Users" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <p> <asp:Label ID="lbResult" CssClass="text-success" runat="server"></asp:Label> </p>
<div class="page-title">
    <div class="">
        <h3>Danh sách tài khoản</h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
    <div class="col-md-12 col-xs-12">
    <div class="x_panel">                
        <asp:Panel ID="pnToolbox" CssClass="row x_title" runat="server">
            <div class="col-md-3 col-xs-12">
                <asp:Panel CssClass="input-group" DefaultButton="btnSearch" ID="pnSearch" runat="server">
                <asp:TextBox ID="txtSearch" placeholder="Nhập tên cần tìm..." CssClass="form-control" runat="server"></asp:TextBox>
                <span class="input-group-btn">
                    <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary" OnClick="btnSearch_Click" runat="server"><i class="fa fa-search" aria-hidden="true"></i></asp:LinkButton>
                    <asp:Hyperlink ID="lbtRefresh" CssClass="btn btn-default"  runat="server"><i class="fa fa-refresh" aria-hidden="true"></i></asp:Hyperlink>
                </span>
                </asp:Panel>                
            </div>
            <div class="col-md-3 col-xs-12">
                <asp:DropDownList ID="ddlUserGroups" AppendDataBoundItems="true" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlUserGroups_SelectedIndexChanged" CssClass="form-control" runat="server">
                    <asp:ListItem Value="0">--Lọc theo phòng ban--</asp:ListItem>
                </asp:DropDownList>
            </div>
            <%--<div class="col-md-3 col-xs-12">
                <asp:TextBox ID="txtSearch" placeholder="Nhập từ khóa..." Width="200" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:TextBox>
            </div>
            <div class="pull-left mright30">
                <asp:Button ID="btnSearch" OnClick="btnSearch_Click" CssClass="btn btn-primary" Text="Tìm" runat="server" />
            </div>            --%>
            <div class="pull-right">
                <asp:Hyperlink ID="hplAdd" CssClass="btn btn-primary" runat="server"> <i class="fa fa-plus"></i> Thêm tài khoản </asp:Hyperlink>
                <asp:Button ID="btnDelete" CssClass="btn btn-danger btn-delete" OnClick="btnDelete_Click" Text="Xóa đã chọn" runat="server" />        
            </div>
        </asp:Panel>       
        <div class="x_content"> 
            <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
            <p>
                <span class="text-danger">Chữ đỏ: tài khoản đã bị khóa.</span> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <span class="text-primary">Chữ xanh: tài khoản đã phân quyền.</span> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <span class="text-mutted">Chữ xám: tài khoản bình thường.</span>
            </p>
            <table id="datatable-checkbox" class="table table-bordered bulk_action">
                <thead>
                <tr>
                    <th class="skin-flat">
                        <input type="checkbox" id="check-all" name="check-all" />
                    </th>
                    <th width="15%">Tên đăng nhập</th>
                    <th width="23%">Họ tên</th>
                    <th width="15%">Chức vụ / Phòng ban</th>
                    <th width="30%">Phân quyền</th>
                    <th width="15%">Hành động</th>                    
                </tr>
                </thead>
                <tbody>
                <asp:Repeater ID="repUsers" OnItemCommand="repUsers_ItemCommand" runat="server">
                    <ItemTemplate>
                    <tr>
                        <td class="skin-flat">
                            <%# (Eval("TypeID") ==  null || !(Eval("TypeID").ToString()=="Admin")) ? 
                                "<input type=\"checkbox\" value=\""+ Eval("ID") +"\" name=\"table_records\" />" : "" %>
                        </td>
                        <td><%# ShowData(Container.DataItem,Eval("Username").ToString()) %>
                            <br />
                            <small> <asp:Literal ID="ltrCreateBy" runat="server" ></asp:Literal> </small>
                        </td>
                        <td><%# ShowData(Container.DataItem,Eval("Fullname").ToString()) %></td>
                        <td> <%# Eval("TypeID") == null ? "" : ShowData(Container.DataItem,
                                     new UserType().LayTenTheoID(Eval("TypeID").ToString())) %>
                            <%# Eval("GroupID") == null ? "" : " / " + ShowData(Container.DataItem,
                                     (new SystemControl.ClassDB.UserGroup()).LayTheoID(Convert.ToInt32(Eval("GroupID").ToString())).Name) %>
                        </td>
                        <td>
                            <asp:Literal ID="ltrPermission" runat="server"></asp:Literal>
                            <span><asp:HyperLink ID="hplPermission" CssClass="btn btn-default btn-xs" NavigateUrl='<%# SystemControl.Connect.Link.UserPermission(Convert.ToInt32(Eval("ID").ToString())) %>' title="Sửa quyền" runat="server"><i class="fa fa-pencil" aria-hidden="true"></i></asp:HyperLink></span>
                        </td>
                        <td>
                            <div class="btn-group">
                                <a href="<%# SystemControl.Connect.Link.EditUser(Convert.ToInt32(Eval("ID").ToString())) %>" title="Chỉnh sửa" class="btn btn-default btn-sm"><i class="fa fa-pencil" aria-hidden="true"></i></a>
                                <asp:LinkButton ID="lnkStatus" runat="server" CommandArgument='<%#Eval("ID")%>' title='<%# Convert.ToInt32(Eval("Status").ToString()) == 1 ? "Khóa" : "Bỏ Khóa" %>'
                                        CommandName="UpdateStatus" class='<%# Convert.ToInt32(Eval("Status").ToString()) == 1 ? "btn btn-danger btn-sm" : "btn btn-success btn-sm" %>'>
                                    <i class="<%# Convert.ToInt32(Eval("Status").ToString()) == 1 ? "fa fa-lock" : "fa fa-unlock-alt" %>" aria-hidden="true"></i>
                                </asp:LinkButton>
                                <asp:LinkButton ID="lnkResetPassword" runat="server" CommandArgument='<%#Eval("ID")%>' title='<%# "Reset Password :" + Application["UpdatePassword"].ToString() %>'
                                        CommandName="ResetPassword" class='btn btn-warning btn-sm btn-required'>
                                    <i class="fa fa-key" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </div>
                        </td>
                    </tr>
                    </ItemTemplate>
                </asp:Repeater>
                </tbody>
            </table> 
            <uc1:Pager runat="server" id="Pager" />
        </div>
    </div>
    </div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">    
    <script type="text/javascript">
        $(document).ready(function () {
            $(".btn-required").click(function () {
                return confirm("Reset mật khẩu sẽ không khôi phục được. Bạn có chắc chắn !");
            });
            $(".btn-delete").click(function () {                
                if ($("input[name=table_records]:checked").length > 0)
                    return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn !");
                else alert("Bạn cần chọn ít nhất 1 dòng để xóa !");
            });

            
        });
    </script>
</asp:Content>