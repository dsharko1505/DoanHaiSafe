<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Folders.aspx.cs" Inherits="View_Personal_Folders" %>
<%@ Register Src="~/View/Internal/NavDocument.ascx" TagPrefix="uc1" TagName="NavDocument" %>
<%@ Register Src="~/View/Text/NavText.ascx" TagPrefix="uc1" TagName="NavText" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function BindEvents() {
            $(document).ready(function () {
                $(".btn-delete-ask").click(function () {
                    return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn ?");
                });
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrTitle" runat="server"></asp:Literal>
        </h3>
    </div>
</div>
<div class="clearfix"></div>
<div class="row">
    <div class="col-md-8 col-xs-12">
    <div class="x_panel">
        <div class="x_content">   
        <div class="form-horizontal form-label-left input_mask">  
        <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
            <table id="datatable-checkbox" class="table table-bordered">
                <thead>
                <tr>
                    <th width="5%">STT</th>
                    <th width="40%">Tên thư mục</th>
                    <th width="40%">Thứ tự</th>
                    <th width="15%">Hành động</th>
                </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="repCategory" OnItemCommand="repCategory_ItemCommand" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td style="vertical-align:middle">
                                <%# (Container.ItemIndex + 1) + (Convert.ToInt32((Request.QueryString["Page"] ?? "1")) - 1) * Convert.ToInt32(Application["PageSize"]) %>
                                <asp:HiddenField ID="hdfID" Value='<%# Eval("ID") %>' runat="server" />
                            </td>
                            <td><asp:Literal ID="ltrName1" Text='<%# Eval("Name") %>' runat="server"></asp:Literal>
                                <asp:TextBox ID="txtName1" Text='<%# Eval("Name") %>' CssClass="form-control" runat="server"></asp:TextBox></td>
                            <td><asp:Literal ID="ltrDescription1" Text='<%# Eval("Order") %>' runat="server"></asp:Literal>
                                <asp:TextBox ID="txtDescription1" Text='<%# Eval("Order") %>' CssClass="form-control" runat="server"></asp:TextBox></td>
                            <td>
                                <div class="btn-group">
                                    <asp:LinkButton ID="lbtSave1" CommandArgument='<%# Container.ItemIndex %>' CommandName="Update" CssClass="btn btn-primary btn-sm" title="Lưu" runat="server"><i class="fa fa-floppy-o" aria-hidden="true"></i></asp:LinkButton>
                                    <asp:LinkButton ID="lbtEdit1" CommandArgument="<%# Container.ItemIndex %>" CommandName="Edit" CssClass="btn btn-default btn-sm" title="Chỉnh sửa" runat="server"><i class="fa fa-pencil" aria-hidden="true"></i></asp:LinkButton>
                                    <asp:LinkButton ID="lnkDelete1" runat="server" CommandArgument='<%# Container.ItemIndex %>' title='Xóa thư mục này'
                                        CommandName="Delete" class="btn btn-danger btn-sm btn-delete-ask">
                                        <i class="fa fa-trash" aria-hidden="true"></i>
                                    </asp:LinkButton>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                    </asp:Repeater>
                    <tr>
                        <td></td>
                        <td><asp:TextBox ID="txtName" CssClass="form-control" runat="server"></asp:TextBox></td>
                        <td><asp:TextBox ID="txtDescription" CssClass="form-control" runat="server"></asp:TextBox></td>
                        <td>
                            <asp:LinkButton ID="lbtSave" CssClass="btn btn-primary btn-sm" OnClick="lbtSave_Click" title="Thêm mới" runat="server"><i class="fa fa-floppy-o" aria-hidden="true"></i></asp:LinkButton>
                        </td>
                    </tr>
                </tbody>
            </table>
            <script type="text/javascript">
                Sys.Application.add_load(BindEvents);
        </script> 
        <%--</ContentTemplate>
        </asp:UpdatePanel>--%>
        </div>
        </div>
    </div>
    </div>
    <div class="col-md-3 col-xs-12">
        <uc1:NavDocument runat="server" id="NavDocument" />
        <uc1:NavText runat="server" ID="NavText" />
    </div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
