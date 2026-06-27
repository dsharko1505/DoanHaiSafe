<%@ Control Language="C#" AutoEventWireup="true" CodeFile="UserInObject.ascx.cs" Inherits="View_UserControl_UserInObject" %>
<ul class="list-inline" style="display:none;">
<asp:Repeater ID="repListUser" runat="server">
    <ItemTemplate>
        <li>
            <a href="#" title="<%# Eval("Fullname") %> (<%# Eval("Status") %>)" class=" <%# Eval("AddClass") %>">                                    
                <%--<img src="<%# Eval("HinhAnh") %>" class="avatar <%# Eval("AddClass") %>" alt="<%# Eval("Fullname") %>" />--%>
                <%# Eval("Fullname") %>
            </a><br />
        </li>
    </ItemTemplate>
</asp:Repeater>
</ul>      

<asp:Literal ID="ltrListUser" runat="server">
</asp:Literal>