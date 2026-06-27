<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="SystemSetting.aspx.cs" Inherits="View_User_SystemSetting" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrTitle" Text="Cấu hình hệ thống" runat="server"></asp:Literal></h3>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
<div class="col-md-8 col-xs-12">
    <div class="x_panel">        
        <div class="x_content">            
            <div class="form-horizontal form-label-left input_mask">
                <p> <asp:Label ID="lbMessage" runat="server"></asp:Label>  </p>
                <asp:Panel CssClass="form-group" ID="pnUnitReceive" runat="server">
                    <asp:Label ID="Label7" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtUnitSent" runat="server">
                        Kính gửi </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtUnitReceive" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox> <br />
                        <small>Ban giám đốc (hoặc bộ phận tiếp nhận thư từ, duyệt phiếu thu/chi,...) </small>
                    </div>
                </asp:Panel>
                <asp:Panel CssClass="form-group" ID="pnUnitsent" runat="server">
                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtUnitSent" runat="server">
                        Đơn vị gửi </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtUnitSent" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox> <br />
                        <small>Đơn vị gửi thông báo và giấy mời họp mặc định</small>
                    </div>
                </asp:Panel>
                <asp:Panel CssClass="form-group" ID="pnExpireNotification" runat="server">
                    <asp:Label ID="Label2" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtExpireNotification" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtExpireNotification">(*)</asp:RequiredFieldValidator>  Thông báo hiệu lực * </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtExpireNotification" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox> <br />
                        <small>Thời gian thông báo hiệu lực (đơn vị tính: ngày)</small>
                    </div>
                </asp:Panel>
                <asp:Panel CssClass="form-group" ID="pnExecutionTime" runat="server">
	                <asp:Label ID="Label3" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtExecutionTime" runat="server">
		                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtExecutionTime">(*)</asp:RequiredFieldValidator> Xử lý công việc * </asp:Label>            
	                <div class="col-md-8 col-sm-8 col-xs-12">
		                <asp:Textbox ID="txtExecutionTime" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox> <br />
		                <small>Thời gian xử lý công việc mặc định (đơn vị tính: ngày)</small>
	                </div>
                </asp:Panel>
                <asp:Panel CssClass="form-group" ID="pnProjectTime" runat="server">
	                <asp:Label ID="Label4" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtProjectTime" runat="server">
		                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtProjectTime">(*)</asp:RequiredFieldValidator> Xử lý dự án * </asp:Label>            
	                <div class="col-md-8 col-sm-8 col-xs-12">
		                <asp:Textbox ID="txtProjectTime" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox> <br />
		                <small>Thời gian xử lý dự án mặc định (đơn vị tính: ngày)</small>
	                </div>
                </asp:Panel>
                <div class="form-group">    
                    <asp:Label ID="Label5" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtPageSize" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtPageSize">(*)</asp:RequiredFieldValidator> Kích thước trang *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtPageSize" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>   <br />
                        <small>Số dòng hiển thị trên 1 trang</small>             
                    </div>
                </div>
                <div class="form-group">    
                    <asp:Label ID="Label6" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtUpdatePassword" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtUpdatePassword">(*)</asp:RequiredFieldValidator> Reset Password *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtUpdatePassword" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                <br />
                        <small>Mật khẩu mặc định khi reset password</small>        
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-md-8 col-sm-8 col-xs-12 col-md-offset-3">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                  
                        <asp:Button ID="btnCancel" ValidationGroup="other" CssClass="btn btn-primary" OnClick="btnCancel_Click" Text="Trở về" runat="server" />                                      
                    </div>
                </div>    
            </div>
        </div>
    </div>
</div>
<div class="col-md-3 col-xs-12">
    <asp:HyperLink ID="hplLogs" CssClass="btn btn-primary col-md-12 col-sm-12 col-xs-12" runat="server">Nhật ký hệ thống</asp:HyperLink>    
    <asp:HyperLink ID="hplHome" CssClass="btn btn-primary col-md-12 col-sm-12 col-xs-12" runat="server">Trở về trang chủ</asp:HyperLink>   
    <asp:LinkButton ID="btnReInstall" OnClick="btnReInstall_Click" CssClass="btn btn-danger col-md-12 col-sm-12 col-xs-12 btn-required-work" runat="server"> <i class="fa fa-refresh" aria-hidden="true"></i> Đặt lại toàn bộ hệ thống </asp:LinkButton>   
</div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $(".btn-required-work").click(function () {
                return confirm("Hành động này sẽ xóa toàn bộ dữ liệu hiện tại. Bạn có chắc chắn ?");
            });
        });
    </script>
</asp:Content>