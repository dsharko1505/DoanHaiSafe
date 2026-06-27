<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Discussions.aspx.cs" Inherits="View_Discussion_Discussions" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>
<%@ Register Src="NavDiscussion.ascx" TagPrefix="uc1" TagName="NavDiscussion" %>
<%@ Register Src="DiscussionsControl.ascx" TagPrefix="uc1" TagName="DiscussionsControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3>
            Thảo luận công việc
        </h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
    <div class="clearfix"></div>
<div class="row mtop10">
<div class="col-md-8 col-sm-8 col-xs-12">   
        <div class="x_panel">
        <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
       <%-- <asp:Panel ID="pnToolbox" CssClass="row" runat="server">            
            <div class="col-md-4 col-xs-12">
                <asp:DropDownList ID="ddlUsers" AppendDataBoundItems="true" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlUsers_SelectedIndexChanged" CssClass="form-control" runat="server">
                    <asp:ListItem Value="0">--Lọc theo người tạo--</asp:ListItem>
                </asp:DropDownList>
            </div>                                          
        </asp:Panel>   --%>  
        <div class="x_content"> 
            <uc1:DiscussionsControl runat="server" id="DiscussionsControl" />
            <uc1:Pager runat="server" id="Pager" />
        </div>        
    </div>
    </div>
    <div class="col-md-3 col-sm-3 col-xs-12">   
        <uc1:NavDiscussion runat="server" ID="NavDiscussion" />
    </div>
</div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

</asp:Content>