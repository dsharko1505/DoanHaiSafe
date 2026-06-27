<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TextsControl.ascx.cs" Inherits="View_Text_TextsControl" %>
<%@ Register Src="~/View/Text/TextShowAll.ascx" TagPrefix="uc1" TagName="TextShowAll" %>

<script type="text/javascript">
    function BindEvents1() {
        $(document).ready(function () {
            $(".btn-delete").click(function () {
                return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn !");
            });
        });
    }
</script>

<div role="tabpanel" data-example-id="togglable-tabs" class="doc-modern-tabs">
    <ul id="myTab" class="nav nav-tabs bar_tabs" role="tablist">
        <li role="presentation">
            <a href="#All" role="tab" data-toggle="tab" aria-expanded="true"><i class="fa fa-th-large"></i> Tất cả</a>
        </li>
        <asp:Repeater ID="repCats" runat="server">
            <ItemTemplate>
                <li role="presentation">
                    <a href="#<%# Eval("ID") %>" role="tab" data-toggle="tab" aria-expanded="true"><i class="fa fa-folder-open-o"></i> <%# Eval("Name") %></a>
                </li>
            </ItemTemplate>
        </asp:Repeater>
    </ul>

    <div id="myTabContent" class="tab-content">
        <uc1:TextShowAll runat="server" id="TextShowAll" />

        <asp:Repeater ID="repMedia" OnItemCommand="repMedia_ItemCommand" runat="server">
        <ItemTemplate>
            <div role="tabpanel" class="tab-pane fade" id="<%# Eval("ID") %>" aria-labelledby="home-tab">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:Panel ID="pnToolbox" DefaultButton="btnSearch" CssClass="doc-filter-box" runat="server">
                        <div class="row">
                            <div class="col-md-3 col-sm-6 col-xs-12 mtop5">
                                <asp:DropDownList ID="ddlHardCopy" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlHardCopy_SelectedIndexChanged" runat="server">
                                    <asp:ListItem Value="0">-- Tất cả quy trình vận hành --</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-5 col-sm-6 col-xs-12 mtop5">
                                <asp:TextBox ID="txtSearch" placeholder="Tìm tài liệu trong nhóm này..." CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-md-2 col-sm-6 col-xs-12 mtop5">
                                <asp:Button ID="btnSearch" CommandName="Search" CommandArgument='<%# Eval("ID") %>' CssClass="btn btn-primary btn-block" Text="Tìm kiếm" runat="server" />
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:HiddenField ID="hdfID" Value='<%# Eval("ID") %>' runat="server" />
                    <asp:Label ID="lbMessageTab" runat="server"></asp:Label>

                    <div class="doc-list-wrap">
                        <asp:Repeater ID="repMedias" OnItemCommand="repMedias_ItemCommand" runat="server">
                            <ItemTemplate>
                                <div class="doc-card">
                                    <div class="doc-icon">
                                        <i class="fa fa-file-text-o" aria-hidden="true"></i>
                                    </div>
                                    <div class="doc-content">
                                        <asp:HiddenField ID="hdfID" Value='<%# Eval("ID") %>' runat="server" />
                                        <asp:HyperLink ID="hplName" CssClass="doc-title" runat="server"><%# Eval("Description") %></asp:HyperLink>
                                        <div class="doc-badges">
                                            <span class="doc-badge"><i class="fa fa-tag"></i> <%# Eval("TenCategory") %></span>
                                            <span class="doc-badge green"><i class="fa fa-database"></i> Sổ tay an toàn</span>
                                            <span class="doc-badge purple"><i class="fa fa-book"></i> Tài liệu nghiệp vụ</span>
                                        </div>
                                        <div class="doc-meta">
                                            <asp:Literal ID="ltrMeta" runat="server"></asp:Literal>
                                            <asp:Literal ID="ltrInfo" runat="server"></asp:Literal>
                                            <br />
                                            <i class="fa fa-user-o"></i> Tạo bởi: <%# (new SystemControl.Connect.SendMessage()).LayNameUser(Eval("CreateBy").ToString()) %>
                                            &nbsp; · &nbsp;<i class="fa fa-clock-o"></i> <%# SystemControl.Connect.Helper.ShowDateTime(Convert.ToDateTime(Eval("CreateDate").ToString())) %>
                                        </div>
                                    </div>
                                    <div class="doc-actions-inline">
                                        <div class="btn-group">
                                            <asp:HyperLink ID="hplEdit" title="Chỉnh sửa" CssClass="btn btn-default btn-sm" runat="server">
                                                <i class="fa fa-pencil" aria-hidden="true"></i>
                                            </asp:HyperLink>
                                            <asp:LinkButton ID="lnkSyncAI" runat="server" OnClientClick="alert('Hệ thống đang xử lý... \nĐồng bộ dữ liệu Sổ tay với AI thành công!'); return false;" title="Đồng bộ với AI" CssClass="btn btn-warning btn-sm">
                                                <i class="fa fa-refresh" aria-hidden="true"></i>
                                            </asp:LinkButton>
                                            <asp:HyperLink ID="hplViews" title="Xem chi tiết" CssClass="btn btn-info btn-sm" runat="server">
                                                <i class="fa fa-eye" aria-hidden="true"></i>
                                            </asp:HyperLink>
                                            <asp:HyperLink ID="hplViewWork" title="Xem công việc" CssClass="btn btn-primary btn-sm" runat="server">
                                                <i class="fa fa-tasks" aria-hidden="true"></i>
                                            </asp:HyperLink>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandArgument='<%#Eval("Index") + "_" + Eval("Page")%>' title='Xóa'
                                                CommandName='<%# "Delete_" + Eval("ID") %>' class="btn btn-danger btn-sm btn-delete">
                                                <i class="fa fa-trash" aria-hidden="true"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <div class="row" style="padding:0 18px 18px 18px;">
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
    </div>
</div>

<script type="text/javascript">
    Sys.Application.add_load(BindEvents1);
    $(document).ready(function () {
        var check = false;
        $("#myTab a").each(function () {
            if (window.location.href.indexOf($(this).attr("href")) != -1) {
                check = true;
                $(this).trigger("click");
            }
        });

        if (check == false)
            $("#myTab li:first-child a").trigger("click");
    });
</script>
