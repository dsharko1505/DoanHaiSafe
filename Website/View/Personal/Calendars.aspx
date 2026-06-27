<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Calendars.aspx.cs" Inherits="View_Personal_Calendars" %>
<%@ Register Src="~/View/Personal/CalendarsControl.ascx" TagPrefix="uc1" TagName="CalendarsControl" %>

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
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">    
    
<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrTitle" Text="Lịch làm việc" runat="server"></asp:Literal></h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="row mtop10">
    <div class="col-md-12 col-xs-12">
        <div class="x_panel">        
            <asp:Panel ID="Panel1" CssClass="row" runat="server">                                               
                <asp:HyperLink ID="hplAddCalendar" CssClass="btn btn-primary col-md-2 col-xs-12 pull-right" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm lịch làm việc</asp:HyperLink>          
            </asp:Panel>               
            <div class="x_content">                                  
                <div role="tabpanel" data-example-id="togglable-tabs">
                    <ul id="myTab" class="nav nav-tabs bar_tabs" role="tablist">
                        <li role="presentation">
                            <a href="#Me" role="tab" data-toggle="tab" aria-expanded="true">Lịch của bạn </a>
                        </li>
                        <li role="presentation">
                            <a href="#Share" role="tab" data-toggle="tab" aria-expanded="true">Được chia sẻ </a>
                        </li>                                     
                    </ul>
                    <div id="myTabContent" class="tab-content">   
                        
                        <div role="tabpanel" class="tab-pane fade" id="Me" aria-labelledby="home-tab">
                            <asp:Panel ID="pnToolbox" DefaultButton="btnSearch1" CssClass="row mbot10 x_title" runat="server">
                                <div class="col-md-3 col-xs-12">
                                    <asp:TextBox ID="txtSearch1" placeholder="Nhập từ khóa..." CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-3 col-xs-12">
                                    <asp:Button ID="btnSearch1" OnClick="btnSearch1_Click" CssClass="btn btn-primary" Text="Tìm" runat="server" />
                                </div>
                            </asp:Panel>                                                                                                 
                            <uc1:CalendarsControl runat="server" id="CalendarsControl1" />
                        </div>
                        <div role="tabpanel" class="tab-pane fade" id="Share" aria-labelledby="home-tab">
                            <asp:Panel ID="Panel2" DefaultButton="btnSearch2" CssClass="row mbot10 x_title" runat="server">
                                <div class="col-md-3 col-xs-12">
                                    <asp:TextBox ID="txtSearch2" placeholder="Nhập từ khóa..." CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-3 col-xs-12">
                                    <asp:Button ID="btnSearch2" OnClick="btnSearch2_Click" CssClass="btn btn-primary" Text="Tìm" runat="server" />
                                </div>
                            </asp:Panel>                                                                                                 
                            <uc1:CalendarsControl runat="server" id="CalendarsControl2" />
                        </div>                        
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
    <script src="/Assets/bootstrap-progressbar/bootstrap-progressbar.min.js"></script>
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