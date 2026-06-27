<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="AddressBook.aspx.cs" Inherits="View_Internal_AddressBook" %>
<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3>Danh bạ tài khoản</h3>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
    <div class="col-md-12 col-xs-12">
    <div class="x_panel">
        
        <asp:Panel ID="pnToolbox" DefaultButton="btnSearch" CssClass="row x_title" runat="server">
            <div class="col-md-3 col-xs-12">
                <asp:TextBox ID="txtSearch" CssClass="form-control" placeholder="Nhập từ khóa..." runat="server"></asp:TextBox>
            </div>      
            <div class="col-md-3 col-xs-12">
                <asp:Button ID="btnSearch" CssClass="btn btn-primary" OnClick="btnSearch_Click" Text="Tìm" runat="server" />
            </div>                      
        </asp:Panel>             
         
        <div class="x_content"> 
            <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
            <div class="row">
            <asp:Repeater ID="repAddress" runat="server">
                <ItemTemplate>
                    <div class="col-md-6 col-sm-6 col-xs-12 profile_details">
                        <div class="well profile_view">
                          <div class="col-sm-12">
                            <h4 class="brief"><i><%# Eval("GroupName") %></i></h4>
                            <div class="left col-xs-12 col-md-9 col-sm-9">
                              <h2><%# Eval("Fullname") %></h2>
                              <ul class="list-unstyled">
                                  <li><i class="fa fa-birthday-cake" aria-hidden="true"></i><strong> Sinh nhật: </strong><%# Eval("Birthday") != null ? Convert.ToDateTime(Eval("Birthday")).ToString("dd/MM/yyyy") : "" %> </li>
                                <li><i class="fa fa-building"></i><strong> Địa chỉ: </strong><%# Eval("Address") %> </li>
                                <li><i class="fa fa-phone"></i><strong> Điện thoại: </strong> <a href="tel:<%# Eval("Phone") %>" ><%# Eval("Phone") %></a> </li>
                                <li><i class="fa fa-envelope" aria-hidden="true"></i><strong> Email: </strong><%# Eval("Email") %> </li>
                              </ul>
                            </div>
                            
                          </div>    
                            <div class="right col-xs-3 col-md-3 col-sm-3 text-center mtop10" style="padding:3px;border:1px solid #dfdfdf;border-radius:8px;">                                  
                                <div style="height:136px; overflow:hidden;background:url('<%# Eval("Avatar") %>') center;background-size:cover;border-radius:8px;">                              
                                </div>
                            </div>                      
                        </div>
                      </div>
                </ItemTemplate>
            </asp:Repeater>                
            </div>
            <uc1:Pager runat="server" id="Pager" />
        </div>        
    </div>
    </div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
