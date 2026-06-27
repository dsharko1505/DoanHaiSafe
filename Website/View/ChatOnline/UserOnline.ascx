<%@ Control Language="C#" AutoEventWireup="true" CodeFile="UserOnline.ascx.cs" Inherits="View_ChatOnline_UserOnline" %>
<link rel="stylesheet" href="/css/malihu-custom-scrollbar/jquery.mCustomScrollbar.css" />
<div class="usersonline" id="usersonline">
    <div class="title">
        <i class="fa fa-comments"></i>
        <span>Trò chuyện online</span> 
        <small class="fa fa-window-maximize">                        
        </small>
        <span class="badge count-chat bg-red"></span>
        
    </div>
<div class="userlist user_list clearfm">
    <ul class="" id="userlist" style="padding-left:10px;">
        <asp:Repeater ID="repUserOnline" runat="server">
            <ItemTemplate>
                <li class="user-item" data-id="<%# Eval("ID") %>">
                    <a target='_blank' href="<%# "/ChatOnline/LiveChat.html?UserID=" + SystemControl.Connect.Encode.Encrypt(Eval("ID").ToString()) %>">
                        <div class="avata-thumbnail">
                            <img src="<%# Eval("Avatar") %>">
                        </div><div class="info-user">
                            <h5 style="margin-top:0;"><%# Eval("Fullname") %></h5> 
                            <p></p>
                        </div>
                    </a></li>
            </ItemTemplate>
        </asp:Repeater>
    </ul>
</div>
    <ul id="menu2" class="userlist chat_noti list-unstyled clearfm" role="menu">                            
        <asp:Literal ID="ltrChat" runat="server"></asp:Literal>
    </ul>
</div>

<script type="text/javascript" src="/css/malihu-custom-scrollbar/jquery.mCustomScrollbar.concat.min.js"></script>
<script type="text/javascript">
    $(document).ready(function () {
        function CountChatUnread() {
            $.ajax({
                type: "POST",
                url: "/Services/Chat.asmx/CountChatUnread",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var result = response.d;
                    if (result > 0) {
                        $(".count-chat").html(result);
                        document.title = "(" + result + ") Bạn có cuộc trò chuyện mới.";
                    }
                    else {
                        document.title = "Hệ thống HaiSafe";
                        $(".count-chat").html("");
                    }
                },
                error: function (msg) {
                    //window.location.reload();
                }
            });
        }
        function GetChatUnread() {
            $.ajax({
                type: "POST",
                url: "/Services/Chat.asmx/GetChatUnread",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var result = response.d;
                    var ketqua = "";
                    $.each(result, function (index, item) {
                        ketqua += "<li class=\"user-item\"><a target='_blank' href=\"" + item.Link + "\">";
                        if (item.Status == true)
                            ketqua += "<div class=\"avata-thumbnail is-online\">";
                        else
                            ketqua += "<div class=\"avata-thumbnail is-offline\">";
                        ketqua += "<img src=\"" + item.Avatar + "\" /></div><div class=\"info-user\"><h5>"
                               + item.Fullname + "</h5> <p class='desc'>" + item.ChatContent + "</p></div></a></li>";
                    });

                    $("#menu2").html(ketqua);
                },
                error: function (msg) {
                    //window.location.reload();
                }
            });
        }
        GetChatUnread();
        CountChatUnread();
        setInterval(function () {
            CountChatUnread();            
            GetChatUnread();
        }, 5000);

        // Bat dau lay trang thai user        
        function GetUserOnline() {
            $.ajax({
                type: "POST",
                url: "/Services/Chat.asmx/GetUserOnline",                
                contentType: "application/json; charset=utf-8",                
                success: function (response) {
                    var result = response.d;                    
                    $.each(result, function (index, item) {                                             
                        if (item.Status == true) {
                            $("#userlist").find("li[data-id=" + item.ID + "]").find(".info-user p").html("<i></i> Đang online").addClass("user-is-online").removeClass("user-is-offline");
                            $(document).find(".chat-form[data-id=" + item.ID + "] .title").addClass("user-is-online").removeClass("user-is-offline");
                        }
                        else {
                            $("#userlist").find("li[data-id=" + item.ID + "]").find(".info-user p").html("<i></i> Không online").addClass("user-is-offline").removeClass("user-is-online");
                            $(document).find(".chat-form[data-id=" + item.ID + "] .title").addClass("user-is-offline").removeClass("user-is-online");
                        } 
                    });
                },
                error: function (msg) {
                    //window.location.reload();
                }
            });
        }
        
        $(".usersonline .title").click(function () {            
            $(".user_list").toggle(0, function () {
                GetUserOnline();
                if ($(this).is(':visible')) {
                    $("#usersonline").css("height", "calc(100% - 12px)");
                    $(".user_list").mCustomScrollbar({ theme: "minimal" });
                } else $("#usersonline").css("height", "auto");
                $(".chat_noti").toggle();
            });
            $(this).toggleClass("active").find("small").toggleClass("fa-window-maximize").toggleClass("fa-window-minimize");            
            setInterval(function () {
                GetUserOnline();
            }, 5000);
        });
        
        $(".userlist").on("click", "a", function (e) {
            if ($(window).width() > 700) {
                e.preventDefault();
                var dataID = $(this).closest("li").attr("data-id");
                if ($(document).find(".chat-form[data-id=" + dataID + "]").length == 0) {
                    var titleForm = $(this).find("h5").text();
                    var rightPosition = $(".usersonline").width() + 10;
                    $(document).find(".chat-form").each(function () {
                        rightPosition += $(this).width() + 10;
                    });
                    var frameSrc = $(this).attr("href");
                    var textAppend = "<div class='chat-form' data-id='" + dataID + "' style='right:" + rightPosition + "px'>";
                    textAppend += "<div class='title " + $(this).closest("li").find("p").attr("class") + "'>" + titleForm;
                    textAppend += "<i class=\"closeWindow fa fa-remove\"></i> </div><iframe frameborder='0' class='frameMessage' src='" + frameSrc + "' </iframe> </div>";
                    $("body").append(textAppend);
                }
            }
        });

        $("body").on("click", ".closeWindow", function () {                        
            var indexThis = $(this).closest(".chat-form").index();            
            $(document).find(".chat-form").each(function () {                
                if ($(this).index() > indexThis)
                    $(this).css("right", $(this).css("right").replace("px", "") - $(this).width() - 10);
            });
            $(this).closest(".chat-form").remove();
        });
    });
</script>