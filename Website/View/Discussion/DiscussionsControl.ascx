<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DiscussionsControl.ascx.cs" Inherits="View_Discussion_DiscussionsControl" %>
<%@ Register Src="~/View/UserControl/UserInObject.ascx" TagPrefix="uc1" TagName="UserInObject" %>

<p>    
    <span class="text-primary">Chữ xanh: Thảo luận bạn đã tạo.</span> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;    
    <span class="text-muted">Chữ xám: Thảo luận bạn được mời.</span>
</p>
<table id="datatable-checkbox" class="table table-bordered bulk_action">
    <thead>
    <tr>     
        <th width="5%">STT</th>                 
        <th width="35%">Tên chủ đề</th>                    
        <th width="40%">Thành viên</th>        
        <th width="20%">Hành động</th>                    
    </tr>
    </thead>
    <tbody>
    <asp:Repeater ID="repDiscussion" OnItemCommand="repDiscussion_ItemCommand" runat="server">
        <ItemTemplate>
            <tr>          
                <td style="vertical-align:middle">
                    <%# (Container.ItemIndex + 1) + (Convert.ToInt32((Request.QueryString["Page"] ?? "1")) - 1) * Convert.ToInt32(Application["PageSize"]) %>
                </td>  
                                                 
                <td><asp:Literal ID="ltrName" runat="server"></asp:Literal>
                    <br /> 
                    <small>
                        <asp:Literal ID="ltrCreate" runat="server"></asp:Literal>                        
                    </small>
                </td>
                <td>
                    <ul class="list-inline" style="display:none;">
                    <asp:Repeater ID="repMember" runat="server">
                        <ItemTemplate>
                            <li>
                                <a href="#" title="<%# Eval("Fullname") %> (<%# Eval("Status") %>)">                                    
                                    <%--<img src="<%# Eval("HinhAnh") %>" class="avatar <%# Eval("AddClass") %>" alt="<%# Eval("Fullname") %>" />--%>
                                    <%# Eval("Fullname") %>
                                </a>
                            </li>
                        </ItemTemplate>
                    </asp:Repeater>
                    </ul>        
                    <uc1:UserInObject runat="server" ID="UserInObject" />
                    <asp:HyperLink ID="hplViewSeleted" CssClass="btn btn-default btn-xs" NavigateUrl='<%# SystemControl.Connect.Link.ChangeUserSelected("Discussion",Convert.ToInt32(Eval("ID").ToString())) %>' title="Sửa thành phần mời họp" runat="server"><i class="fa fa-pencil" aria-hidden="true"></i></asp:HyperLink>                                                                                                             
                </td>                                
                <td>
                    <div class="btn-group">
                        <asp:HyperLink ID="hplViews" NavigateUrl='<%# SystemControl.Connect.Link.DiscussionDetail(Convert.ToInt32(Eval("ID").ToString())) %>' title="Xem" 
                            CssClass="btn btn-info btn-sm" runat="server">
                            <i class="fa fa-eye" aria-hidden="true"></i>
                        </asp:HyperLink>                       
                        <asp:LinkButton ID="lnkDelete" runat="server" CommandArgument='<%#Eval("ID")%>' title='Xóa thảo luận này'
                            CommandName="DeleteDiscussions" class="btn btn-danger btn-sm btn-delete-discussion">
                            <i class="fa fa-trash" aria-hidden="true"></i>
                        </asp:LinkButton>
                    </div>
                </td>
            </tr>                      
        </ItemTemplate>
    </asp:Repeater>
    </tbody>
</table>
<script type="text/javascript">
    $(document).ready(function () {

        $(".btn-delete-discussion").click(function () {
            return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn !");
        });
    });
</script>