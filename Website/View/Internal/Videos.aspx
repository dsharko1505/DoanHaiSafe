<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Videos.aspx.cs" Inherits="View_Internal_Videos" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .haisafe-video-table th,
        .haisafe-video-table td {
            vertical-align: middle !important;
        }

        .video-thumb-wrap {
            width: 180px;
            max-width: 100%;
        }

        .video-thumb-link {
            position: relative;
            display: block;
            overflow: hidden;
            border-radius: 10px;
            border: 1px solid #e5edf7;
            background: #f3f7fb;
            box-shadow: 0 6px 16px rgba(15, 23, 42, 0.08);
        }

        .video-thumb-link img {
            width: 100%;
            height: 100px;
            object-fit: cover;
            display: block;
            transition: transform .2s ease;
        }

        .video-thumb-link:hover img {
            transform: scale(1.04);
        }

        .video-play-icon {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            width: 42px;
            height: 42px;
            border-radius: 50%;
            background: rgba(220, 38, 38, 0.94);
            color: #fff;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 16px;
            box-shadow: 0 8px 20px rgba(220, 38, 38, 0.35);
        }

        .video-type-badge {
            display: inline-block;
            margin-top: 8px;
            padding: 4px 9px;
            border-radius: 999px;
            background: #eef6ff;
            color: #1d4ed8;
            font-size: 12px;
            font-weight: 600;
        }

        .video-title-link {
            font-weight: 700;
            color: #184b9b;
            line-height: 1.45;
        }

        .video-meta {
            display: block;
            margin-top: 6px;
            color: #6b7280;
            font-size: 12px;
        }

        @media (max-width: 768px) {
            .video-thumb-wrap { width: 140px; }
            .video-thumb-link img { height: 80px; }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">    
    <h3><asp:Literal ID="ltrTitle" Text="Danh sách hướng dẫn" runat="server"></asp:Literal></h3>
    <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>    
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
            <asp:HyperLink ID="hplAddVideos" CssClass="btn btn-primary col-md-2 col-xs-12 pull-right" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm mới</asp:HyperLink>                      
        </asp:Panel>                                           
        <div class="x_content">                          
            <p> <asp:Label ID="lbMessage" runat="server"></asp:Label> </p>   
            <div class="overflow_hidden">
            <%--<asp:Repeater ID="repMedias" Visible="false" OnItemCommand="repMedias_ItemCommand" runat="server">
                <ItemTemplate>
                    <div class="col-md-55">
                        <div class="thumbnail">
                          <div class="image view view-first">
                            <img src="<%# Eval("Thumbnail") %>" alt="image">
                            <div class="mask no-caption">
                              <a class="contain video-fancybox" href="<%# Eval("EmbedUrl") %>" data-video-id="<%# Eval("ID") %>"></a>
                              <div class="tools tools-bottom">
                                  <a href="<%# Eval("EmbedUrl") %>" class="video-fancybox" data-video-id="<%# Eval("ID") %>"><i class="fa fa-eye"></i></a>
                                  <asp:HyperLink ID="hplEdit" NavigateUrl='<%# SystemControl.Connect.Link.EditVideo(Convert.ToInt32(Eval("ID"))) %>'
                                      runat="server"><i class="fa fa-pencil"></i></asp:HyperLink>
                                  <asp:LinkButton ID="lnkDelete" CssClass="btn-delete" CommandName="delete" CommandArgument='<%# Eval("ID") %>' runat="server"><i class="fa fa-trash"></i></asp:LinkButton>
                              </div>
                            </div>
                          </div>
                          <div class="caption">
                            <strong>
                                <a class="video-fancybox" href="<%# Eval("EmbedUrl") %>" data-video-id="<%# Eval("ID") %>"><%# Eval("Name") %></a>
                            </strong>
                          </div>
                        </div>
                      </div>
                </ItemTemplate>
            </asp:Repeater>--%>
            </div>
            <table id="datatable-checkbox" class="table table-bordered bulk_action haisafe-video-table">
    <thead>
    <tr>
        <th width="4%">STT</th>
        <th width="16%">Hình video</th>
        <th width="28%">Tiêu đề</th>
        <th width="37%">Tóm tắt</th>                                    
        <th width="15%">Hành động</th>
    </tr>
    </thead>
    <tbody>
    <asp:Repeater ID="repMedias" OnItemCommand="repMedias_ItemCommand" runat="server">
        <ItemTemplate>
        <tr>
            <td><%# Eval("Order") %></td>
            <td>
                <div class="video-thumb-wrap">
                    <a class="video-thumb-link" href="<%# SystemControl.Connect.Link.VideoDetail(Convert.ToInt32(Eval("ID").ToString())) %>" title="Xem hướng dẫn nhanh">
                        <img src="<%# Eval("Thumbnail") %>" alt="Hình video" />
                        <span class="video-play-icon"><i class="fa fa-play" aria-hidden="true"></i></span>
                    </a>
                    <span class="video-type-badge"><i class="fa fa-youtube-play" aria-hidden="true"></i> Video hướng dẫn</span>
                </div>
            </td>
            <td>
                <a href="<%# SystemControl.Connect.Link.VideoDetail(Convert.ToInt32(Eval("ID").ToString())) %>" class="video-title-link"><%# Eval("Name") %></a>
                <span class="video-meta">
                    <i class="fa fa-user-circle" aria-hidden="true"></i>
                    Tạo bởi: <%# (new SystemControl.Connect.SendMessage()).LayNameUser(Eval("CreateBy").ToString()) %>
                    <br />
                    <i class="fa fa-clock-o" aria-hidden="true"></i>
                    <%# SystemControl.Connect.Helper.ShowDateTime(Convert.ToDateTime(Eval("CreateDate").ToString())) %>
                </span>
            </td>
            <td><%# SystemControl.Connect.Helper.GetSummary(Eval("Note").ToString(),200)%></td>
            <td>                                            
                <div class="btn-group">
                <asp:HyperLink ID="hplEdit" NavigateUrl='<%# SystemControl.Connect.Link.EditVideo(Convert.ToInt32(Eval("ID").ToString())) %>' title="Chỉnh sửa" 
                    CssClass="btn btn-default btn-sm" runat="server">
                    <i class="fa fa-pencil" aria-hidden="true"></i>
                </asp:HyperLink>
                <asp:HyperLink ID="hplViews" NavigateUrl='<%# SystemControl.Connect.Link.VideoDetail(Convert.ToInt32(Eval("ID").ToString())) %>' title="Xem" 
                    CssClass="btn btn-info btn-sm" runat="server">
                    <i class="fa fa-eye" aria-hidden="true"></i>
                </asp:HyperLink>                                                                                                                              
                <asp:LinkButton ID="lnkDelete" runat="server" title='Xóa'
                    CommandName="delete" CommandArgument='<%# Eval("ID") %>' CssClass="btn btn-danger btn-sm btn-delete">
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
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $(".btn-delete").click(function () {
                return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn !");
            });

        });
    </script>
</asp:Content>