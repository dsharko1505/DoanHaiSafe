<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LiveChat.aspx.cs" Inherits="View_ChatOnline_LiveChat" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">    
    <link href="/Assets/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"/>    
    <link href="/css/chat.css?v=12" rel="stylesheet"/>    
    <link rel="icon" href="/css/img/icon_logo.png" type="image/png" />      
</head>
<body>
    <form id="form1" runat="server">
       
    <div class="load-message">        
        <div class="messageList" id="messageList">
            <asp:Literal ID="ltrMessageList" runat="server"></asp:Literal>     
            <asp:HiddenField ID="hdfID" runat="server" />  
        </div>   
        <div id="messageUnRead"> 
            <asp:Literal ID="ltrMessageUnread" runat="server"></asp:Literal>                
        </div>
    </div>
    <div class="form-chat">
        <asp:TextBox ID="txtContent" CssClass="txt txtContent" TextMode="MultiLine" runat="server"></asp:TextBox>
        <div class="button">
            <asp:Button ID="btnSubmit" CssClass="btn btn-primary btn-sm btnAddFile" OnClick="btnSubmit_Click" Text="Gửi" runat="server" />
            <a id="btnDuyet" class="fa fa-folder-open text-primary btn btn-default btn-sm btnDuyet"></a>
        </div>               
    </div>  
    <script type="text/javascript" src="/Assets/js/jquery-1.11.1.min.js"></script>
     
    <link rel="preload" href="/Assets/source/jquery.fancybox.css?v=2.1.5" type="text/css" media="screen" />
    <link  rel="preload" href="/Assets/font-awesome/css/font-awesome.min.css" />      
    <script type="text/javascript" src="/Assets/source/jquery.fancybox.pack.js?v=2.1.5"></script>
    <script type="text/javascript" src="/ckfinder/ckfinder.js"></script>
    <script type="text/javascript">        
        $(window).load(function () {
            $("link").each(function () {
                if ($(this).attr("rel") == "preload")
                    $(this).attr("rel", "stylesheet");
            });         
            try { $(".fancybox").click(function (e) {                    
                    window.parent.jQuery.fancybox.open({
                        href: $(this).attr("href"),
                    }); e.preventDefault();
                });
            } catch (error) { $(".fancybox").fancybox(); }            
        });
        $(document).ready(function () {
            $(".txtContent").focus();
            $(".btnDuyet").click(function () {
            var btnDuyet = $(this);
            var finder = new CKFinder();
            finder.selectActionFunction = function (fileUrl) {
                $('#<%=txtContent.ClientID %>').val(fileUrl);
                    btnDuyet.closest(".form-chat").find(".btnAddFile").trigger("click");
                };
                finder.popup();
            });
            $('textarea').keydown(function (e) {
                if (e.keyCode == 13) {
                    $(".btnAddFile").trigger("click");
                }
            });

            $(".load-message").animate({
                scrollTop: $("#messageList").height()
            }, 0);            

            var timer = $("#hdfID").val();           
            setInterval(function () {
                var tabActive = "true";                
                $.ajax({
                    type: "POST",
                    url: "/Services/Chat.asmx/GetByUserIDByTime",
                    data: "{timer:'" + timer + "',id:'" + <%= SystemControl.Connect.Encode.Decrypt(Request.QueryString["UserID"]) %> + "',active:'"+tabActive+"'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var result = response.d;                        
                        $("#messageUnRead").html(result);
                    },
                    error: function (msg) {
                        //window.location.reload();
                    }
                }).done(function () {
                    if ($(".load-message").scrollTop() >= $("#messageList").height() - $(".load-message").height() - 50) {
                        $(".load-message").animate({
                            scrollTop: $("#messageList").height()
                        }, 0);
                    }
                });                
            }, 2000);
            $(document).on("click", ".message-item", function () {
                $(this).find(".viewed").toggle();
            });
        });        
    </script>      
    </form>
</body>
</html>
