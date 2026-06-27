<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Pager.ascx.cs" Inherits="View_UserControl_Pager" %>
<asp:Panel CssClass="row" ID="pnPager" runat="server">
    <div class="dataTables_paginate paging_simple_numbers">
        <ul class="pagination">
            <asp:Literal ID="ltrPaging" runat="server"></asp:Literal>
        </ul>
    </div>
</asp:Panel>
