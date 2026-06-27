<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Documents.aspx.cs" Inherits="View_Internal_Documents" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>
<%@ Register Src="~/View/Internal/TabDocument.ascx" TagPrefix="uc1" TagName="TabDocument" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function BindEvents1() {
            $(document).ready(function () {
                $(".btn-delete").click(function () {
                    return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn !");
                });
            });
        }
    </script>

    <style>
        /* ========================================== */
        /* CSS GIAO DIỆN BẢNG TIN TỨC / TÀI LIỆU MỚI  */
        /* ========================================== */
        .news-table-wrapper {
            background: #fff;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.05);
            margin-top: 15px;
            overflow: hidden;
        }
        .news-table {
            width: 100%;
            margin-bottom: 0;
            border-collapse: collapse;
        }
        .news-table thead th {
            background-color: #f8fafc !important;
            color: #475569 !important;
            font-weight: 700 !important;
            padding: 16px 15px !important;
            border-bottom: 2px solid #e2e8f0 !important;
            border-top: none !important;
            text-transform: uppercase;
            font-size: 12px;
        }
        .news-table tbody td {
            padding: 15px !important;
            vertical-align: middle !important;
            border-bottom: 1px solid #f1f5f9 !important;
            border-top: none !important;
            color: #334155;
        }
        .news-table tbody tr:hover {
            background-color: #f8fafc;
        }

        /* Định dạng Ảnh */
        .news-img {
            width: 80px;
            height: 56px;
            object-fit: cover;
            border-radius: 6px;
            border: 1px solid #e2e8f0;
            background: #f1f5f9;
        }

        /* Định dạng Chữ */
        .news-title {
            font-weight: 700;
            color: #1e293b;
            font-size: 15px;
            text-decoration: none;
            display: block;
            margin-bottom: 5px;
            transition: color 0.2s;
        }
        .news-title:hover {
            color: #1877f2;
            text-decoration: none;
        }
        .news-meta {
            font-size: 12px;
            color: #64748b;
        }
        .news-meta i { margin-right: 3px; color: #94a3b8; }
        
        .news-desc {
            color: #475569;
            font-size: 13px;
            line-height: 1.5;
            display: -webkit-box;
            -webkit-line-clamp: 2; /* Cắt chữ sau 2 dòng */
            -webkit-box-orient: vertical;
            overflow: hidden;
        }

        /* Định dạng nút Hành động (Icon) */
        .action-icons a {
            color: #94a3b8;
            font-size: 18px;
            margin: 0 6px;
            transition: all 0.2s;
            display: inline-block;
        }
        .action-icons a:hover {
            color: #1877f2;
            transform: scale(1.1);
        }
        .action-icons a.btn-delete:hover i {
            color: #ef4444 !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrTitle" Text="Thông tin nội bộ" runat="server"></asp:Literal></h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>

<div class="row mtop10">
    <div class="col-md-12 col-xs-12">
        <div class="x_panel" style="border: none; box-shadow: none; background: transparent; padding: 0;">        
            
            <asp:Panel ID="Panel1" CssClass="row" runat="server" style="margin-bottom: 20px;">                                
                <asp:HyperLink ID="hplAddCat" CssClass="btn btn-primary col-md-2 col-xs-12 pull-right" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm thể loại</asp:HyperLink>
                <asp:HyperLink ID="hplAddDocument" CssClass="btn btn-primary col-md-2 col-xs-12 pull-right" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm thông tin nội bộ</asp:HyperLink>          
            </asp:Panel>                
            
            <div class="x_content" style="background: #fff; padding: 20px; border-radius: 8px; box-shadow: 0 1px 4px rgba(0,0,0,0.05);">                        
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
                            
                            <asp:Panel ID="pnToolbox" DefaultButton="btnSearch" CssClass="row mbot10 x_title" runat="server" style="border-bottom: none; margin-bottom: 20px;">
                                <div class="col-md-4 col-xs-12">
                                    <asp:TextBox ID="txtSearch" placeholder="Nhập từ khóa tìm kiếm..." CssClass="form-control" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-2 col-xs-12">
                                    <asp:Button ID="btnSearch" OnClick="btnSearch_Click" CssClass="btn btn-primary" Text="Tìm kiếm" runat="server" style="width: 100%; margin-top: 2px;" />
                                </div>
                            </asp:Panel> 
                            
                            <p> <asp:Label ID="lbMessage" runat="server"></asp:Label> </p>   
                            
                            <div class="news-table-wrapper">
                                <table class="table news-table">
                                    <thead>
                                        <tr>
                                            <th width="5%" class="text-center">STT</th>
                                            <th width="12%" class="text-center">Hình ảnh</th>
                                            <th width="35%">Tiêu đề tài liệu</th>
                                            <th width="33%">Tóm tắt nội dung</th>                                    
                                            <th width="15%" class="text-center">Hành động</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                    <asp:Repeater ID="repMedia" OnItemCommand="repMedia_ItemCommand" runat="server">
                                        <ItemTemplate>
                                        <tr>
                                            <td class="text-center"><strong><%# Eval("Order") %></strong></td>
                                            
                                            <td class="text-center">
                                                <img src='<%# GetNewsImage(Eval("Attachments")) %>' class="news-img" alt="IMG" onerror="this.onerror=null;this.src='/Assets/css/img/logo.png';" />
                                            </td>

                                            <td>
                                                <a href="<%# SystemControl.Connect.Link.DocumentDetail(Convert.ToInt32(Eval("ID").ToString())) %>" class="news-title"> <%# Eval("Name") %></a>
                                                <div class="news-meta">
                                                    <i class="fa fa-user-circle"></i> <%# (new SystemControl.Connect.SendMessage()).LayNameUser(Eval("CreateBy").ToString()) %> &nbsp;|&nbsp;
                                                    <i class="fa fa-clock-o"></i> <%# SystemControl.Connect.Helper.ShowDateTime(Convert.ToDateTime(Eval("CreateDate").ToString())) %>
                                                </div>
                                            </td>
                                            
                                            <td>
                                                <div class="news-desc" title='<%# Eval("Note") %>'>
                                                    <%# SystemControl.Connect.Helper.GetSummary(Eval("Note").ToString(), 150) %>
                                                </div>
                                            </td>
                                            
                                            <td class="text-center action-icons">                                           
                                                <asp:HyperLink ID="hplViews" NavigateUrl='<%# SystemControl.Connect.Link.DocumentDetail(Convert.ToInt32(Eval("ID").ToString())) %>' title="Xem chi tiết" runat="server">
                                                    <i class="fa fa-eye"></i>
                                                </asp:HyperLink>

                                                <asp:HyperLink ID="hplEdit" NavigateUrl='<%# SystemControl.Connect.Link.EditDocument(Convert.ToInt32(Eval("ID").ToString())) %>' title="Chỉnh sửa" runat="server">
                                                    <i class="fa fa-pencil-square-o"></i>
                                                </asp:HyperLink>                                                                                                                                                                                                                               
                                                
                                                <asp:LinkButton ID="lnkDelete" runat="server" title='Xóa' CommandName='<%# "Delete_" + Eval("ID") %>' class="btn-delete">
                                                    <i class="fa fa-trash-o" style="color: #cbd5e1;"></i>
                                                </asp:LinkButton>
                                            </td>
                                        </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    </tbody>
                                </table>
                            </div>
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

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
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