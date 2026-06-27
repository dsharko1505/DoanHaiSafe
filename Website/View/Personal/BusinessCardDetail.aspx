<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="BusinessCardDetail.aspx.cs" Inherits="View_Personal_BusinessCardDetail" %>
<%@ Register Src="~/View/UserControl/AttractmentList.ascx" TagPrefix="uc1" TagName="AttractmentList" %>
<%@ Register Src="~/View/UserControl/UserInObject.ascx" TagPrefix="uc1" TagName="UserInObject" %>
<%@ Register Src="~/View/Personal/NavPersonal.ascx" TagPrefix="uc1" TagName="NavPersonal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">    
    <h3><asp:Literal ID="ltrAlbumName" runat="server"></asp:Literal></h3>
    <p class="text-muted"><asp:Label ID="lbInfo" runat="server"></asp:Label>     
    </p>                
</div>
    <div class="clearfix"></div>
<div class="row mtop10">
    <div class="col-md-8 col-xs-12">        
        <div class="x_panel">
            <h2>Thông tin chi tiết</h2>
            <div class="x_content">
                <table class="table table-hover">                      
                    <tr>
                        <th width="25%"> Họ tên </th>
                        <td>
                            <asp:Literal ID="ltrFullname" runat="server"></asp:Literal>
                        </td>
                    </tr>    
                    <tr>
                        <th width="25%"> Số điện thoại </th>
                        <td>
                            <asp:Literal ID="ltrPhone" runat="server"></asp:Literal>
                        </td>
                    </tr>    
                    <tr>
                        <th width="25%"> Email </th>
                        <td>
                            <asp:Literal ID="ltrEmail" runat="server"></asp:Literal>
                        </td>
                    </tr>    
                    <tr>
                        <th width="25%"> Địa chỉ </th>
                        <td>
                            <asp:Literal ID="ltrAddress" runat="server"></asp:Literal>
                        </td>
                    </tr>    
                    <tr>
                        <th width="25%"> Ghi chú </th>
                        <td>
                            <asp:Literal ID="ltrNote" runat="server"></asp:Literal>
                        </td>
                    </tr>    
                </table>
            </div>           
        </div>
    </div>
    <div class="col-md-3 col-xs-12">    
        <uc1:NavPersonal runat="server" id="NavPersonal" />
    </div>
</div>      
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
