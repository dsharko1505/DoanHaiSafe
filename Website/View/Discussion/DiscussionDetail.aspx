<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="DiscussionDetail.aspx.cs" Inherits="View_Discussion_DiscussionDetail" %>
<%@ Register Src="~/View/UserControl/UserInObject.ascx" TagPrefix="uc1" TagName="UserInObject" %>
<%@ Register Src="~/View/UserControl/AttractmentList.ascx" TagPrefix="uc1" TagName="AttractmentList" %>
<%@ Register Src="~/View/UserControl/CommentControl.ascx" TagPrefix="uc1" TagName="CommentControl" %>
<%@ Register Src="NavDiscussion.ascx" TagPrefix="uc1" TagName="NavDiscussion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <p> <asp:Label ID="lbResult" CssClass="text-success" runat="server"></asp:Label> </p>
<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrName" runat="server"></asp:Literal></h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
    <div class="col-md-8 col-xs-12">
        <div class="x_panel">    
            <div class="x_title text">
                <h2>Nội dung thảo luận</h2>        
                <div class="clearfix"></div>
            </div>                   
            <div class="x_content">   
                <asp:Literal ID="ltrContent" runat="server"></asp:Literal>             
                <table class="table table-hover mtop10">         
                    <uc1:AttractmentList runat="server" ID="AttractmentList" />
                </table>
            </div>
            <div class="x_title">
                <h2>Thành viên thảo luận</h2>        
                <div class="clearfix"></div>
            </div>     
            <div class="x_content">      
                <uc1:UserInObject runat="server" id="UserView" />                                      
            </div>
        </div>
        <uc1:CommentControl runat="server" ID="CommentControl" />
    </div>
    <div class="col-md-3 col-xs-12">
        <uc1:NavDiscussion runat="server" ID="NavDiscussion" />
    </div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
<script type="text/javascript">
       
</script>
</asp:Content>
