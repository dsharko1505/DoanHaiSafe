<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TabDocument.ascx.cs" Inherits="View_Internal_TabDocument" %>
<asp:Repeater ID="repMedia" OnItemCommand="repMedia_ItemCommand" runat="server">
<ItemTemplate>
    <div role="tabpanel" class="tab-pane fade" id="<%# Eval("ID") %>" aria-labelledby="home-tab">                        
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>
        <asp:Panel ID="pnToolbox" DefaultButton="btnSearch" CssClass="row mbot10 x_title" runat="server">
            <div class="col-md-3 col-xs-12">
                <asp:TextBox ID="txtSearch" placeholder="Nhập từ khóa..." CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-3 col-xs-12">
                <asp:Button ID="btnSearch" CommandName="Search" CommandArgument='<%# Eval("ID") %>' CssClass="btn btn-primary" Text="Tìm" runat="server" />
            </div>
        </asp:Panel>
        <asp:HiddenField ID="hdfID" Value='<%# Eval("ID") %>' runat="server" />
        <p> <asp:Label ID="lbMessageTab" runat="server"></asp:Label> </p>       
        <table id="datatable-checkbox" class="table table-bordered bulk_action">
            <thead>
            <tr>
                <th width="5%">STT</th>
                <th width="12%" class="text-center">Hình ảnh</th>
                <th width="35%">Tiêu đề</th>
                <th width="33%">Tóm tắt</th>                                    
                <th width="15%">Hành động</th>
            </tr>
            </thead>
            <tbody>
            <asp:Repeater ID="repMedias" OnItemCommand="repMedias_ItemCommand" runat="server">
                <ItemTemplate>
                <tr>
                    <td><%# Eval("Order") %></td>
                    <td class="text-center">
                        <img src='<%# GetNewsImage(Eval("Attachments")) %>' class="news-img" alt="IMG" onerror="this.onerror=null;this.src='/Assets/css/img/logo.png';" />
                    </td>
                    <td><a href="<%# SystemControl.Connect.Link.DocumentDetail(Convert.ToInt32(Eval("ID").ToString())) %>" class="text-primary"> <%# Eval("Name") %></a><br />
                        <small>
                            Tạo bởi: <%# (new SystemControl.Connect.SendMessage()).LayNameUser(Eval("CreateBy").ToString()) %>
                            , vào lúc <%# SystemControl.Connect.Helper.ShowDateTime(Convert.ToDateTime(Eval("CreateDate").ToString())) %>
                        </small>
                    </td>
                    <td><%# SystemControl.Connect.Helper.SpitText(Eval("Note").ToString(),300) %></td>
                    <td>                                            
                        <div class="btn-group">
                        <asp:HyperLink ID="hplEdit" NavigateUrl='<%# SystemControl.Connect.Link.EditDocument(Convert.ToInt32(Eval("ID").ToString())) %>' title="Chỉnh sửa" 
                            CssClass="btn btn-default btn-sm" runat="server">
                            <i class="fa fa-pencil" aria-hidden="true"></i>
                        </asp:HyperLink>
                        <asp:HyperLink ID="hplViews" NavigateUrl='<%# SystemControl.Connect.Link.DocumentDetail(Convert.ToInt32(Eval("ID").ToString())) %>' title="Xem" 
                            CssClass="btn btn-info btn-sm" runat="server">
                            <i class="fa fa-eye" aria-hidden="true"></i>
                        </asp:HyperLink>                                                                                                            
                        <asp:LinkButton ID="lnkDelete" runat="server" CommandArgument='<%#Eval("Index") + "_" + Eval("Page")%>' title='Xóa'
                            CommandName='<%# "Delete_" + Eval("ID") %>' class="btn btn-danger btn-sm btn-delete">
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
    </div>
</ItemTemplate>
</asp:Repeater>       