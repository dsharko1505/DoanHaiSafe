<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="SystemLogs.aspx.cs" Inherits="View_User_SystemLogs" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3>Nhật ký hệ thống</h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
    <div class="col-md-12 col-xs-12">
    <div class="x_panel">
        <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
        <asp:Panel ID="pnToolbox" CssClass="row x_title" runat="server">
            <div class="col-md-3 col-xs-12">
                <asp:DropDownList ID="ddlUsers" AppendDataBoundItems="true" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlUsers_SelectedIndexChanged" CssClass="form-control" runat="server">
                    <asp:ListItem Value="0">--Lọc theo tài khoản --</asp:ListItem>
                </asp:DropDownList>
            </div>            
        </asp:Panel>               
        <div class="x_content">             
            <table class="table table-bordered">
                <thead>
                <tr>
                    <th width="2%">STT</th>   
                    <th>Thời gian</th>
                    <th>Tài khoản</th>                    
                    <th>Địa chỉ IP</th>
                    <th>Hành động</th>                    
                </tr>
                </thead>
                <tbody>
                <asp:Repeater ID="repLogs" runat="server">
                    <ItemTemplate>
                    <tr>
                        <td style="vertical-align:middle">
                            <%# (Container.ItemIndex + 1) + (Convert.ToInt32((Request.QueryString["Page"] ?? "1")) - 1) * Convert.ToInt32(Application["PageSize"]) %>
                        </td> 
                        <td>
                            <%# Convert.ToDateTime(Eval("Time")).ToString("dd/MM/yyyy HH:mm:ss") %>
                        </td>
                        <td>
                            <%# Eval("Username") %>
                        </td>                        
                        <td>
                            <%# Eval("IDAddress") %>
                        </td>
                        <td>
                            <%# Eval("Action") %>
                        </td>
                    </tr>
                    </ItemTemplate>
                </asp:Repeater>
                </tbody>
            </table>
            <uc1:Pager runat="server" id="Pager" />
        </div>
    </div>
</div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
