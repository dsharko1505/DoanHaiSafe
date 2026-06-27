<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Message.aspx.cs" Inherits="View_Personal_Message" %>

<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3>Tất cả tin nhắn</h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
<div class="col-md-12 col-sm-12 col-xs-12">
    <div class="x_panel">          
        <p>                
            <span class="text-danger">Chữ đỏ: tin nhắn quan trọng.</span> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <span class="text-primary">Chữ xanh: tin nhắn bình thường.</span> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <span class="text-muted">Chữ đen: tin nhắn đã xem.</span> 
        </p>  
        <div class="row x_title">
                <asp:LinkButton ID="btnDelete" CssClass="btn pull-right btn-danger btn-delete col-md-2 col-xs-12" OnClick="btnDelete_Click" runat="server"><i class="fa fa-times" aria-hidden="true"></i> Xóa tất cả</asp:LinkButton>        
               <asp:LinkButton ID="btnViewed" CssClass="btn pull-right btn-primary  col-md-2 col-xs-12" OnClick="btnViewed_Click" runat="server"><i class="fa fa-check" aria-hidden="true"></i> Đã xem tất cả</asp:LinkButton>        
            </div>
        <div class="x_content">               
        <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
        <ul class="list-unstyled timeline" style="overflow:hidden;">
        <asp:Repeater ID="repMessage" OnItemCommand="repMessage_ItemCommand" runat="server">           
        <ItemTemplate>
            <li>
                <div class="block">
                    <div class="tags">
                        <a href="<%# Eval("Link") %>" class="tag <%# Convert.ToBoolean(Eval("Status")) == false ? Convert.ToInt32(Eval("Level")) == 1 ? "bg-danger" : "bg-primary" : "bg-muted" %> ">
                            <span> <%# SystemControl.Connect.Helper.ShowDate(Convert.ToDateTime(Eval("CreateDate"))) %> </span></a>
                    </div>
                    <div class="block_content">
                        <h2 class="title">
                            <a href="<%# Eval("Link") %>" class="<%# Convert.ToBoolean(Eval("Status")) == false ? Convert.ToInt32(Eval("Level")) == 1 ? "text-danger" : "text-primary" : "text-muted" %> "><%# Eval("Name") %></a>                            
                        </h2>
                        <div class="byline">
                            <span><%# SystemControl.Connect.Helper.ShowTime(Convert.ToDateTime(Eval("CreateDate"))) %></span> bởi <a> <%# (new SystemControl.Connect.SendMessage()).LayNameUser(Eval("CreateBy").ToString()) %> </a>
                            <asp:LinkButton ID="lbtViewed" CssClass="btn btn-success btn-xs pull-right" title="Đã xem" CommandName="CheckViewed" CommandArgument='<%# Eval("ID") %>' runat="server"> <i class="fa fa-check" aria-hidden="true"></i> </asp:LinkButton>
                            <asp:LinkButton ID="lbtDeleted" CssClass="btn btn-danger btn-xs pull-right" title="Xóa" CommandName="DeleteIt" CommandArgument='<%# Eval("ID") %>' runat="server"> <i class="fa fa-times" aria-hidden="true"></i> </asp:LinkButton>
                            <asp:HiddenField ID="hdfStatus" Value='<%# Eval("Status") ?? false %>' runat="server" />                            
                            <asp:HiddenField ID="hdfID" Value='<%# Eval("ID") %>' runat="server" />                            
                        </div>
                        <p class="excerpt"> <%# Eval("Description") ?? "Đối tượng đã bị xóa !" %></p>
                        
                    </div>
                </div>
            </li>
        </ItemTemplate>
        </asp:Repeater>                    
        </ul>
        <uc1:Pager runat="server" ID="Pager" />
    </div>
    </div>
</div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $(".btn-delete").click(function () {
                return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn !");
            });            
        });
    </script>
</asp:Content>
