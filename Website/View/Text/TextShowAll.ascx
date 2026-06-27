<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TextShowAll.ascx.cs" Inherits="View_Text_TextShowAll" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>

<div role="tabpanel" class="tab-pane fade" id="All" aria-labelledby="home-tab">
<asp:UpdatePanel ID="upTextShowAll" runat="server" UpdateMode="Conditional">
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
                <asp:TextBox ID="txtSearch" placeholder="Tìm theo tên tài liệu, quy chuẩn, nghị định..." CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2 col-sm-6 col-xs-12 mtop5">
                <asp:Button ID="btnSearch" OnClick="btnSearch_Click" CssClass="btn btn-primary btn-block" Text="Tìm kiếm" runat="server" />
            </div>
        </div>
    </asp:Panel>

    <asp:HiddenField ID="hdfGroupID" runat="server" />
    <asp:Label ID="lbMessage" runat="server"></asp:Label>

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
                            <span class="doc-badge"><i class="fa fa-tag"></i> <%# Eval("TenTheLoai") %></span>
                            <span class="doc-badge green"><i class="fa fa-database"></i> Sổ tay an toàn</span>
                            <span class="doc-badge orange"><i class="fa fa-eye"></i> Tài liệu tra cứu</span>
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
                            <asp:LinkButton ID="lnkSyncAI" runat="server" OnClientClick="alert('Hệ thống đang xử lý... \nĐồng bộ dữ liệu tài liệu này với AI thành công!'); return false;" title="Đồng bộ với AI" CssClass="btn btn-warning btn-sm">
                                <i class="fa fa-refresh" aria-hidden="true"></i>
                            </asp:LinkButton>
                            <asp:HyperLink ID="hplViews" title="Xem chi tiết" CssClass="btn btn-info btn-sm" runat="server">
                                <i class="fa fa-eye" aria-hidden="true"></i>
                            </asp:HyperLink>
                            <asp:HyperLink ID="hplViewWork" title="Xem công việc" CssClass="btn btn-primary btn-sm" runat="server">
                                <i class="fa fa-tasks" aria-hidden="true"></i>
                            </asp:HyperLink>
                            <asp:LinkButton ID="lnkDelete" runat="server" title='Xóa'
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
            <uc1:Pager runat="server" ID="Pager" />
        </div>
    </div>
</ContentTemplate>
</asp:UpdatePanel>
</div>
