<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NavHeader.ascx.cs" Inherits="View_UserControl_NavHeader" %>

<div class="top_nav">
    <style>
	.nav_menu{position:relative;}
	.nav_menu:before{content:"";position:absolute;z-index:1;background:url();height:100%;width:200px;left:0px;right:0;margin:auto;}

	</style>
    <div class="nav_menu">
    <nav >     
        <div class="nav toggle">
            <a id="menu_toggle" style="color:#333 !important"><i class="fa fa-bars"></i></a>
        </div>   
        
        <ul class="nav navbar-nav navbar-right">                                
            <li>
                <a href="javascript:;" class="user-profile dropdown-toggle" data-toggle="dropdown" aria-expanded="false">        
                    <asp:Image ID="imgAvatar" runat="server" />       
                    <asp:Label ID="lbFullname" runat="server"></asp:Label>
                <span class=" fa fa-angle-down"></span>
                </a>
                <ul class="dropdown-menu dropdown-usermenu pull-right">            
                    <li><asp:HyperLink ID="hplChangeAvatar" runat="server"><i class="fa fa-address-card pull-right"></i> Đổi ảnh đại diện</asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplProfile" runat="server"><i class="fa fa-user pull-right"></i> Trang cá nhân</asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplPassword" runat="server"><i class="fa fa-key pull-right"></i> Đổi mật khẩu</asp:HyperLink></li>
                    <li><asp:LinkButton ID="hplLogout" OnClick="hplLogout_Click" ValidationGroup="group111" runat="server"><i class="fa fa-sign-out pull-right"></i> Đăng xuất</asp:LinkButton></li>            
                </ul>
            </li>           
            <li role="presentation" class="dropdown">
                <a href="javascript:;" class="dropdown-toggle count-number" data-toggle="dropdown" aria-expanded="false">
                <i class="fa fa-globe count-fa" style="font-size:26px;position:relative;top:3px;"></i>
                <span class="badge count-noti bg-red">
                    <asp:Literal ID="ltrCount" runat="server" ></asp:Literal>
                </span>
                </a>
                <ul id="menu1" class="dropdown-menu list-unstyled msg_list" role="menu">                            
                    <asp:Literal ID="ltrTest" runat="server"></asp:Literal>
                </ul>
            </li>                
        </ul>
    </nav>
    </div>
</div>
<script type="text/javascript">
    $(document).ready(function () {
        function CountNoti() {
            $.ajax({
                type: "POST",
                url: "/Services/Messages.asmx/CountNew",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var result = response.d;
                    if (result > 0) {
                        $(".count-noti").html(result);
                        document.title = "(" + result + ") Bạn có tin nhắn mới.";
                        if (result > 9) {
                            $(".count-noti").html("9+");
                            document.title = "(9+) Bạn có tin nhắn mới.";
                        }
                    }
                    else {
                        $(".count-noti").html("");
                        document.title = "Hệ thống HaiSafe";
                    }
                },
                error: function (msg) {
                    //window.location.reload();
                }
            });
        }

        function GetTopNoti(top) {            
            $.ajax({
                type: "POST",
                url: "/Services/Messages.asmx/GetTop",
                data: "{top:'" + top +"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var result = response.d;
                    var ketqua = "";
                    $.each(result, function (index, item) {                        
                        ketqua += "<li><a href=\"" + item.Link + "\"><div>";
                        if (item.TrangThai == false)
                            ketqua += "<span class=\"badge bg-red\">Mới</span> ";
                        ketqua += "<strong> "+ item.Ten +"</strong>";                        
                        ketqua += "</div><span>" + item.MoTa + "</span></a></li>";                        
                    });
                    ketqua += "<li><div class=\"text-center\"><a href=\"/Personal/Message.html\"><strong>Xem tất cả tin nhắn <i class=\"fa fa-angle-right\"></i></strong></a></div><button class='btn-primary set-readall'> <i class=\"fa fa-check\"></i> </button></li>";
                    $("#menu1").html(ketqua);
                },
                error: function (msg) {
                   // window.location.reload();
                }
            });                        
        }
        
        CountNoti();        
        $(".count-number").click(function () {
            GetTopNoti('5');
        });
        setInterval(function () {            
            CountNoti();            
        }, 5000);
        $()
        $("#menu1").on("click", ".set-readall", function (event) {
            event.preventDefault()
            $.ajax({
                type: "POST",
                url: "/Services/Messages.asmx/SetReadAll",                
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    CountNoti();
                },
                error: function (msg) {
                    // window.location.reload();
                }
            });
        });
        
    });
</script>