<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CalendarsControl.ascx.cs" Inherits="View_Personal_CalendarsControl" %>
<%@ Register Src="~/View/UserControl/UserInObject.ascx" TagPrefix="uc1" TagName="UserInObject" %>

<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate> 
<p> <asp:Label ID="lbMessage" runat="server"></asp:Label> </p>
<asp:HiddenField ID="hdfKeyWord" runat="server" />
<p>    
    <span class="text-primary">Chữ xanh: Lịch làm việc còn hiệu lực.</span> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;    
    <span class="text-muted">Chữ xám: Lịch làm việc hết hiệu lực.</span>
</p>
<table id="datatable-checkbox" class="table table-bordered bulk_action">
    <thead>
    <tr>
        <th width="2%">STT</th>
        <th width="32%">Tiêu đề</th>                                        
        <th width="34%">Thành viên được xem</th>                                    
        <th width="17%">Thời gian</th>
        <th width="15%">Hành động</th>
    </tr>
    </thead>
    <tbody>
    <asp:Repeater ID="repMedia" OnItemCommand="repMedia_ItemCommand" runat="server">
        <ItemTemplate>
        <tr>
            <td><%# Eval("Order") %></td>
            <td><asp:Literal ID="ltrName" runat="server"></asp:Literal> <br />
                <small>
                    Tạo bởi: <%# (new SystemControl.Connect.SendMessage()).LayNameUser(Eval("CreateBy").ToString()) %>
                    , vào lúc <%# SystemControl.Connect.Helper.ShowDateTime(Convert.ToDateTime(Eval("CreateDate").ToString())) %>
                </small>
            </td>
            <td>
                <ul class="list-inline" style="display:none;">
                <asp:Repeater ID="repViewSeleted" runat="server">
                    <ItemTemplate>
                        <li>
                            <a href="#" title="<%# Eval("Fullname") %> (<%# Eval("Status") %>)">                                    
                                <img src="<%# Eval("HinhAnh") %>" class="avatar <%# Eval("AddClass") %>" alt="<%# Eval("Fullname") %>" />
                            </a>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>                        
                </ul>          
                <uc1:UserInObject runat="server" ID="UserInObject" />
                <asp:HyperLink ID="hplViewSeleted" CssClass="btn btn-default btn-xs" 
                    NavigateUrl='<%# SystemControl.Connect.Link.ChangeUserSelected("Calendar",Convert.ToInt32(Eval("ID").ToString())) %>' 
                    title="Sửa thành viên được xem" runat="server"><i class="fa fa-pencil" aria-hidden="true"></i></asp:HyperLink> 
            </td>
            <td>
                <asp:Literal ID="ltrProgressbar" runat="server"></asp:Literal>                                                                    
                <small>
                    Từ: <%# Eval("StartTime") == null ? "Không xác định" : SystemControl.Connect.Helper.ShowDateTime(Convert.ToDateTime(Eval("StartTime"))) %> <br />
                    Đến: <%# Eval("EndTime") == null ? "Không xác định" : SystemControl.Connect.Helper.ShowDateTime(Convert.ToDateTime(Eval("EndTime"))) %>
                    <br />                    
                </small>
            </td>
            <td>                                            
                <div class="btn-group">
                <asp:HyperLink ID="hplEdit" NavigateUrl='<%# SystemControl.Connect.Link.EditCalendar(Convert.ToInt32(Eval("ID").ToString())) %>' title="Chỉnh sửa" 
                    CssClass="btn btn-default btn-sm" runat="server">
                    <i class="fa fa-pencil" aria-hidden="true"></i>
                </asp:HyperLink>
                <asp:HyperLink ID="hplViews" NavigateUrl='<%# SystemControl.Connect.Link.CalendarDetail(Convert.ToInt32(Eval("ID").ToString())) %>' title="Xem" 
                    CssClass="btn btn-info btn-sm" runat="server">
                    <i class="fa fa-eye" aria-hidden="true"></i>
                </asp:HyperLink>                                                                                                                              
                <asp:LinkButton ID="lnkDelete" runat="server" title='Xóa'
                    CommandName='<%# "Delete_" + Eval("ID") %>' CommandArgument='<%# Eval("Index") +"_"+ Eval("Page") %>' class="btn btn-danger btn-sm btn-delete">
                    <i class="fa fa-trash" aria-hidden="true"></i>
                </asp:LinkButton>
                </div>
            </td>
        </tr>
        </ItemTemplate>
    </asp:Repeater>
    </tbody>
</table>           
<div class="row">
    <div class="pull-right paging_simple_numbers">
        <ul class="pagination">
        <asp:Repeater ID="repPagination" OnItemCommand="repPagination_ItemCommand" runat="server">
        <ItemTemplate>
            <li class="paginate_button <%# Eval("Class") %>">
                <asp:LinkButton ID="lbtPage" CommandName="pagination" CommandArgument='<%# Eval("Number") +"_"+ Eval("Index") %>' runat="server">
                    <%# Eval("Text") %>
                </asp:LinkButton>
            </li>
        </ItemTemplate>
        </asp:Repeater>
        </ul>
    </div>
</div>  
</ContentTemplate>
</asp:UpdatePanel>  