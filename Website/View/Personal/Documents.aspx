<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Documents.aspx.cs" Inherits="View_Personal_Documents" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>
<%@ Register Src="~/View/Personal/TabDocument.ascx" TagPrefix="uc1" TagName="TabDocument" %>
<%@ Register Src="~/View/UserControl/UserInObject.ascx" TagPrefix="uc1" TagName="UserInObject" %>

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
        <h3><asp:Literal ID="ltrTitle" Text="Tài liệu của bạn" runat="server"></asp:Literal></h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="row mtop10">
    <div class="col-md-12 col-xs-12">
        <div class="x_panel">        
            <asp:Panel ID="Panel1" CssClass="row" runat="server">                               
                <asp:HyperLink ID="hplAddCat" CssClass="btn btn-primary col-md-2 col-xs-12 pull-right" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm thư mục</asp:HyperLink>
                <asp:HyperLink ID="hplAddDocument" CssClass="btn btn-primary col-md-2 col-xs-12 pull-right" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm Tài liệu</asp:HyperLink>          
            </asp:Panel>               
            <div class="x_content">                       
                <div role="tabpanel" data-example-id="togglable-tabs">
                    <ul id="myTab" class="nav nav-tabs bar_tabs" role="tablist">
                        <li role="presentation">
                            <a href="#All" role="tab" data-toggle="tab" aria-expanded="true">Tất cả</a>
                        </li>
                    <asp:Repeater ID="repCats" runat="server">                        
                        <ItemTemplate>
                            <li role="presentation">
                                <a href="#<%# Eval("ID") %>" role="tab" data-toggle="tab" aria-expanded="true"><%# Eval("Name") %></a>
                            </li>
                        </ItemTemplate>
                    </asp:Repeater>                        
                    </ul>
                    <div id="myTabContent" class="tab-content">   
                        <div role="tabpanel" class="tab-pane fade" id="All" aria-labelledby="home-tab">    
                            <asp:Panel ID="pnToolbox" DefaultButton="btnSearch" CssClass="row mbot10 x_title" runat="server">
                                <div class="col-md-3 col-xs-12">
                                    <asp:TextBox ID="txtSearch" placeholder="Nhập từ khóa..." CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-3 col-xs-12">
                                    <asp:Button ID="btnSearch" OnClick="btnSearch_Click" CssClass="btn btn-primary" Text="Tìm" runat="server" />
                                </div>
                            </asp:Panel> 
                            <p> <asp:Label ID="lbMessage" runat="server"></asp:Label> </p>   
                            <table id="datatable-checkbox" class="table table-bordered bulk_action">
                                <thead>
                                <tr>
                                    <th width="2%">STT</th>
                                    <th width="40%">Tiêu đề</th>
                                    <th width="43%">Thành viên được xem</th>                                    
                                    <th width="15%">Hành động</th>
                                </tr>
                                </thead>
                                <tbody>
                                <asp:Repeater ID="repMedia" OnItemCommand="repMedia_ItemCommand" runat="server">
                                    <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("Order") %></td>
                                        <td><a href="<%# SystemControl.Connect.Link.PDocumentDetail(Convert.ToInt32(Eval("ID").ToString())) %>" class="text-primary"> <%# Eval("Name") %></a><br />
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
                                                NavigateUrl='<%# SystemControl.Connect.Link.ChangeUserSelected("PDocument",Convert.ToInt32(Eval("ID").ToString())) %>' 
                                                title="Sửa thành viên được xem" runat="server"><i class="fa fa-pencil" aria-hidden="true"></i></asp:HyperLink> 
                                        </td>
                                        <td>                                            
                                            <div class="btn-group">
                                            <asp:HyperLink ID="hplEdit" NavigateUrl='<%# SystemControl.Connect.Link.EditPDocument(Convert.ToInt32(Eval("ID").ToString())) %>' title="Chỉnh sửa" 
                                                CssClass="btn btn-default btn-sm" runat="server">
                                                <i class="fa fa-pencil" aria-hidden="true"></i>
                                            </asp:HyperLink>
                                            <asp:HyperLink ID="hplViews" NavigateUrl='<%# SystemControl.Connect.Link.PDocumentDetail(Convert.ToInt32(Eval("ID").ToString())) %>' title="Xem" 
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
                        <uc1:TabDocument runat="server" id="TabDocument" />                                    
                    </div>
                </div>                     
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