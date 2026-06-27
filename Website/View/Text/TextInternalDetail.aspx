<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="TextInternalDetail.aspx.cs" Inherits="View_Text_TextInternalDetail" %>
<%@ Register Src="~/View/UserControl/AttractmentList.ascx" TagPrefix="uc1" TagName="AttractmentList" %>
<%@ Register Src="~/View/Text/NavTextUser.ascx" TagPrefix="uc1" TagName="NavTextUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrProjectName" runat="server"></asp:Literal></h3>
        <p class="text-muted"><asp:Label ID="lbInfo" runat="server"></asp:Label></p>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
    <div class="col-md-8 col-xs-12">
        <div class="x_panel">

            <%-- THÔNG TIN CƠ BẢN --%>
            <div class="x_title">
                <h2>Thông tin cơ bản</h2>
                <div class="clearfix"></div>
            </div>
            <div class="x_content">
                <table class="table table-hover">
                    <tr>
                        <th width="25%">Thể loại tài liệu</th>
                        <td width="75%"><asp:Literal ID="ltrCategory" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th width="25%">Nhóm tài liệu</th>
                        <td width="75%"><asp:Literal ID="ltrHardCopy" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th width="25%">Nguồn tài liệu</th>
                        <td width="75%"><asp:Literal ID="ltrSourceText" runat="server"></asp:Literal></td>
                    </tr>
                </table>
            </div>

            <%-- THÔNG TIN FILE --%>
            <div class="x_title">
                <h2>Thông tin file</h2>
                <div class="clearfix"></div>
            </div>
            <div class="x_content">
                <table class="table table-hover">
                    <uc1:AttractmentList runat="server" ID="AttractmentList" />
                </table>
            </div>

            <%-- THÔNG TIN THỜI GIAN --%>
            <div class="x_title">
                <h2>Thông tin khác</h2>
                <div class="clearfix"></div>
            </div>
            <div class="x_content">
                <table class="table table-hover">
                    <tr>
                        <th width="25%">Ngày ban hành</th>
                        <td width="75%"><asp:Literal ID="ltrSignDate" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th width="25%">Ngày hết hiệu lực</th>
                        <td width="75%"><asp:Literal ID="ltrDeadline" runat="server"></asp:Literal></td>
                    </tr>
                </table>
           
                <table class="table table-hover">
                    <tr>
                        <th width="25%">Ghi chú nội bộ</th>
                        <td width="75%"><asp:Literal ID="ltrInternalNote" runat="server"></asp:Literal></td>
                    </tr>
                </table>
            </div>

        </div>
    </div>
    <div class="col-md-3 col-xs-12">
        <asp:HyperLink ID="hplEdit" CssClass="btn btn-primary col-md-12 col-sm-12 col-xs-12" runat="server">
            <i class="fa fa-pencil"></i> Chỉnh sửa
        </asp:HyperLink>
        <uc1:NavTextUser runat="server" id="NavTextUser" />
    </div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
