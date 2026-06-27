<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="SDocuments.aspx.cs" Inherits="View_Personal_SDocuments" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>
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
        <h3><asp:Literal ID="ltrTitle" Text="Tài liệu được chia sẻ" runat="server"></asp:Literal></h3>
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
            </asp:Panel> 
            <div class="x_content">                                                      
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
                    <asp:Repeater ID="repMedia" runat="server">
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

                            </td>
                            <td>                                            
                                <div class="btn-group">                                            
                                <asp:HyperLink ID="hplViews" NavigateUrl='<%# SystemControl.Connect.Link.PDocumentDetail(Convert.ToInt32(Eval("ID").ToString())) %>' title="Xem" 
                                    CssClass="btn btn-info btn-sm" runat="server">
                                    <i class="fa fa-eye" aria-hidden="true"></i>
                                </asp:HyperLink>                                                                                                                                                                          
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
