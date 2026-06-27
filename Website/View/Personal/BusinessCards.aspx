<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="BusinessCards.aspx.cs" Inherits="View_Personal_BusinessCards" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function BindEvents1() {
            $(document).ready(function () {
                $(".btn-delete").click(function () {
                    return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn !");
                });
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        
<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrTitle" Text="Danh thiếp" runat="server"></asp:Literal></h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="row mtop10">
    <div class="col-md-12 col-xs-12">
        <div class="x_panel">        
            <asp:Panel ID="pnToolbox" DefaultButton="btnSearch" CssClass="row mbot10 x_title" runat="server">
                <div class="col-md-3 col-xs-12">
                    <asp:TextBox ID="txtSearch" placeholder="Nhập từ khóa..." CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:TextBox>
                </div>
                <div class="col-md-3 col-xs-12">
                    <asp:Button ID="btnSearch" OnClick="btnSearch_Click" CssClass="btn btn-primary" Text="Tìm" runat="server" />
                </div>
                <asp:HyperLink ID="hplAddCard" CssClass="btn btn-primary col-md-2 col-xs-12 pull-right" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm danh thiếp</asp:HyperLink>          
            </asp:Panel> 
            <div class="x_content">                                                      
                <p> <asp:Label ID="lbMessage" runat="server"></asp:Label> </p>   
                <table id="datatable-checkbox" class="table table-bordered bulk_action">
                    <thead>
                    <tr>
                        <th width="2%">STT</th>
                        <th width="20%">Họ tên</th>
                        <th width="20%">Email</th>
                        <th width="20%">Điện thoại</th>
                        <th width="23%">Địa chỉ</th>                        
                        <th width="15%">Hành động</th>
                    </tr>
                    </thead>
                    <tbody>
                    <asp:Repeater ID="repMedia" OnItemCommand="repMedia_ItemCommand" runat="server">
                        <ItemTemplate>
                        <tr>
                            <td style="vertical-align:middle">
                                <%# (Container.ItemIndex + 1) + (Convert.ToInt32((Request.QueryString["Page"] ?? "1")) - 1) * Convert.ToInt32(Application["PageSize"]) %>
                            </td>
                            <td><a href="<%# SystemControl.Connect.Link.BusinessCardDetail(Convert.ToInt32(Eval("ID").ToString())) %>" class="text-primary"> <%# Eval("Fullname") %></a><br />                                
                            </td>
                            <td>
                                 <%# Eval("Email") %>
                            </td>
                            <td>
                                 <%# Eval("Phone") %>
                            </td>
                            <td>
                                 <%# Eval("Address") %>
                            </td>
                            <td>                                            
                                <div class="btn-group">
                                    <asp:HyperLink ID="hplEdit" NavigateUrl='<%# SystemControl.Connect.Link.EditBusinessCard(Convert.ToInt32(Eval("ID").ToString())) %>' title="Chỉnh sửa" 
                                        CssClass="btn btn-default btn-sm" runat="server">
                                        <i class="fa fa-pencil" aria-hidden="true"></i>
                                    </asp:HyperLink>
                                    <asp:HyperLink ID="hplViews" NavigateUrl='<%# SystemControl.Connect.Link.BusinessCardDetail(Convert.ToInt32(Eval("ID").ToString())) %>' title="Xem" 
                                        CssClass="btn btn-info btn-sm" runat="server">
                                        <i class="fa fa-eye" aria-hidden="true"></i>
                                    </asp:HyperLink>                                                                                                                              
                                    <asp:LinkButton ID="lnkDelete" runat="server" title='Xóa'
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
                <uc1:Pager runat="server" ID="Pager" />                        
            </div>
        </div>                     
    </div>        
        
    <script type="text/javascript">
        Sys.Application.add_load(BindEvents1);
    </script>    
</div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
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
</asp:Content>