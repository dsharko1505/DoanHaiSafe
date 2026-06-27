<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoadMessage.aspx.cs" Inherits="View_ChatOnline_LoadMessage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="/Assets/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"/>    
    <link href="/css/chat.css?v=4" rel="stylesheet"/>
    <link href="/Assets/font-awesome/css/font-awesome.min.css" rel="stylesheet"/>      
    <link rel="icon" href="/css/img/icon_logo.png" type="image/png" />            
</head>
<body>
    <form id="form1" runat="server">
    <div class="messageList" id="messageList">
        <asp:Repeater ID="repMessageList" runat="server">
            <ItemTemplate>
                <div class="message-item <%# Eval("Class") %>"><img width="25" src="<%# Eval("Avatar") %>"> 
                    <p><%# Eval("Content") %></p> </div>
            </ItemTemplate>
        </asp:Repeater>
        <div id="messageUnRead">
            
        </div>
    </div>
        <script type="text/javascript" src="/Assets/js/jquery-1.11.1.min.js"></script>
        <script type="text/javascript">
            $(document).ready(function () {
                function GetParameterValues(param) {
                    var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
                    for (var i = 0; i < url.length; i++) {
                        var urlparam = url[i].split('=');
                        if (urlparam[0] == param) {
                            return urlparam[1];
                        }
                    }
                }

                $("body, html").animate({
                    scrollTop: $(document).height()
                }, 0)
                setInterval(function () {                   
                    $.ajax({
                        type: "POST",
                        url: "/Services/Chat.asmx/GetByUserIDByNull",
                        data: "{id:'" + GetParameterValues("UserID") + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            var result = response.d;
                            var ketqua = "";
                            $.each(result, function (index, item) {
                                ketqua += "<div class=\"message-item " + item.Class + "\"><img width='25' src='" + item.Avatar + "' /> <p> " + item.Content + " </p> </div>";
                            });
                            $("#messageUnRead").html(ketqua);
                        },
                        error: function (msg) {
                            //window.location.reload();
                        }
                    });
                    $("body, html").animate({
                        scrollTop: $(document).height()
                    }, 0)
                }, 1000);
            });
        </script>
    </form>
</body>
</html>
